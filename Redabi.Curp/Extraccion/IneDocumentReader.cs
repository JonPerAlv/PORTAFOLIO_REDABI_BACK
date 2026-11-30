using System.Diagnostics;
using Microsoft.Extensions.Options;
using Redabi.Curp.Contratos;
using Redabi.Curp.Modelo;
using Redabi.Curp.Validacion;

namespace Redabi.Curp.Extraccion;

/// <summary>
/// Lector del reverso de la credencial para votar. Reutiliza entera la infraestructura del
/// lector de CURP (rasterizado, QR, preproceso y OCR) y solo aporta la logica propia del
/// formato: el QR de qr.ine.mx y la MRZ TD1.
///
/// DOS RUTAS, NINGUNA OBLIGATORIA:
///
///   1. QR de texto plano. Da el numero de identificacion, el CIC, la fecha de emision y
///      el folio, con confianza 1.0 porque un QR decodifica exacto o no decodifica.
///   2. MRZ. Da el nombre y la fecha de vencimiento, que el QR no lleva, y el numero por
///      segunda via. Su fiabilidad la dicen sus cuatro digitos verificadores, no el OCR.
///
/// La corroboracion entre las dos es lo unico que cruza fuentes independientes; el resto
/// son comprobaciones de un dato consigo mismo.
///
/// NO SE ASUME "UNA PAGINA = UNA CARA". El reverso se busca, no se indexa por numero de
/// pagina: se miran todas las paginas en busca de QR y de bloques de MRZ, y se emparejan
/// por numero de identificacion. Asi da igual que el archivo traiga una cara por pagina,
/// las dos en la misma hoja, o varias credenciales.
/// </summary>
public sealed class IneDocumentReader : IIneDocumentReader
{
    private readonly IPdfTextoNativo _textoNativo;
    private readonly IPdfRasterizador _rasterizador;
    private readonly ILectorQr _lectorQr;
    private readonly IPreprocesadorImagen _preprocesador;
    private readonly IOcrEngine _ocr;
    private readonly IneOpciones _opciones;
    private readonly ValidadorEntradaPdf _validador;
    private readonly SemaphoreSlim _limiteConcurrencia;
    private readonly ExtractorCamposImpresos _extractor = new();

    public IneDocumentReader(
        IPdfTextoNativo textoNativo,
        IPdfRasterizador rasterizador,
        ILectorQr lectorQr,
        IPreprocesadorImagen preprocesador,
        IOcrEngine ocr,
        IOptions<IneOpciones> opciones)
    {
        _textoNativo = textoNativo;
        _rasterizador = rasterizador;
        _lectorQr = lectorQr;
        _preprocesador = preprocesador;
        _ocr = ocr;
        _opciones = opciones.Value;
        _validador = new ValidadorEntradaPdf(textoNativo);
        _limiteConcurrencia = new SemaphoreSlim(Math.Max(1, _opciones.Entrada.ConcurrenciaMaxima));
    }

    public async Task<IneLecturaResultado> LeerAsync(Stream pdf, CancellationToken ct = default)
    {
        var cronometro = Stopwatch.StartNew();
        var segundos = _opciones.Entrada.TimeoutSegundos;

        // La validacion de entrada va FUERA del semaforo: rechazar un archivo de 50 MB no
        // debe esperar a que se libere un hueco de OCR. Mismo criterio que el lector de CURP.
        var bytes = await _validador.ValidarYLeerAsync(pdf, _opciones.Entrada, ct).ConfigureAwait(false);

        await _limiteConcurrencia.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            // El presupuesto arranca al conseguir turno, no al entrar al metodo: el semaforo
            // es de toda la aplicacion y contar la cola hace fallar por timeout documentos
            // que nunca se llegaron a procesar.
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(segundos));
            using var enlazado = CancellationTokenSource.CreateLinkedTokenSource(ct, timeout.Token);

            try
            {
                return await ProcesarAsync(bytes, cronometro, enlazado.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (timeout.IsCancellationRequested && !ct.IsCancellationRequested)
            {
                throw new TimeoutException($"El analisis supero el limite de {segundos} segundos.");
            }
        }
        finally
        {
            _limiteConcurrencia.Release();
        }
    }

    // ---------------------------------------------------------------------------------
    private async Task<IneLecturaResultado> ProcesarAsync(byte[] bytes, Stopwatch cronometro, CancellationToken ct)
    {
        var advertencias = new List<string>();

        // --- Ruta 1: Capa de texto nativa (intento ultra-rápido ~5ms para PDFs digitales) ---
        var bloques = new List<(int Pagina, string[] Lineas, OrigenDato Origen)>();

        string? textoNativo = null;
        using (var ms = new MemoryStream(bytes, writable: false))
        {
            textoNativo = await _textoNativo.ExtraerAsync(ms, ct).ConfigureAwait(false);
        }

        if (!string.IsNullOrWhiteSpace(textoNativo))
        {
            var curpsNativo = CurpEstructura.Buscar(textoNativo);
            var mrzNativo = MrzTd1.Buscar(textoNativo);
            var camposNativo = _extractor.Extraer(textoNativo, OrigenDato.TextoNativo, 1.0);

            // Fast-path: Si el PDF es digital y ya tiene CURP o MRZ con nombre completo:
            if ((curpsNativo.Count > 0 && (camposNativo.Nombres.TieneValor || camposNativo.ApellidoPaterno.TieneValor)) || mrzNativo.Count > 0)
            {
                foreach (var bloque in mrzNativo)
                {
                    bloques.Add((1, bloque, OrigenDato.TextoNativo));
                }

                var credsNativo = Emparejar(new List<(int, DatosQrIne)>(), bloques, camposNativo, textoNativo, advertencias);
                if (credsNativo.Count > 0)
                {
                    cronometro.Stop();
                    return new IneLecturaResultado
                    {
                        Credenciales = credsNativo,
                        ImagenPagina1Base64 = null,
                        Duracion = cronometro.Elapsed,
                        TextoFuente = _opciones.Salida.IncluirTextoFuente ? textoNativo : null,
                        Advertencias = advertencias,
                    };
                }
            }
        }

        // --- Rasterizado ÚNICO (200 DPI): una sola pasada en memoria para QR, OCR y Vista Previa ---
        var dpiUnico = _opciones.Ocr.DpiOcr is { Length: > 0 } ? _opciones.Ocr.DpiOcr[0] : 200;
        var paginas = await RasterizarAsync(bytes, dpiUnico, ct).ConfigureAwait(false);
        var imagenPrimeraPagina = paginas.Count > 0 ? ImagenDeSalida(paginas[0]) : null;

        // --- Ruta 2: QR sobre las páginas ya en memoria (~10ms) -----------------------
        var (porQr, geometrias) = LeerQrEnPaginas(paginas, ct);

        // --- Ruta 3: OCR sobre las MISMAS páginas (sin segundo rasterizado) -----------
        var textoOcr = new List<string>();
        if (bloques.Count == 0 && paginas.Count > 0)
        {
            var porOcr = await LeerMrzConPaginasAsync(paginas, textoOcr, geometrias, ct).ConfigureAwait(false);
            bloques.AddRange(porOcr);
        }

        // Extraer campos impresos (CURP anverso, nombres anverso, etc.) de todo el texto acumulado
        var textoTotal = (textoNativo ?? "") + "\n" + string.Join("\n", textoOcr);
        var camposImpresos = _extractor.Extraer(textoTotal, OrigenDato.Ocr, 0.95);

        // --- Emparejado y construccion -----------------------------------------------
        var credenciales = Emparejar(porQr, bloques, camposImpresos, textoTotal, advertencias);

        if (credenciales.Count == 0)
        {
            advertencias.Add(
                "No se detecto ninguna credencial legible en el archivo. " +
                "Revise que el archivo contenga el anverso o reverso de la credencial y que la imagen no este borrosa.");
        }

        cronometro.Stop();

        return new IneLecturaResultado
        {
            Credenciales = credenciales,
            ImagenPagina1Base64 = imagenPrimeraPagina,
            Duracion = cronometro.Elapsed,
            TextoFuente = _opciones.Salida.IncluirTextoFuente && (textoOcr.Count > 0 || !string.IsNullOrWhiteSpace(textoNativo))
                ? textoTotal
                : null,
            Advertencias = advertencias,
        };
    }

    // ---------------------------------------------------------------------------------
    /// <summary>
    /// Decodifica QR sobre las páginas ya rasterizadas en memoria, sin volver a rasterizar.
    /// </summary>
    private (List<(int Pagina, DatosQrIne Datos)> PorQr, Dictionary<int, GeometriaQr> Geometrias)
        LeerQrEnPaginas(IReadOnlyList<ImagenPagina> paginas, CancellationToken ct)
    {
        var encontrados = new List<(int, DatosQrIne)>();
        var geometrias = new Dictionary<int, GeometriaQr>();

        foreach (var pagina in paginas)
        {
            ct.ThrowIfCancellationRequested();

            foreach (var codigo in _lectorQr.Decodificar(pagina, ct))
            {
                if (!CamposDesdeQrIne.TryLeer(codigo.Texto, out var datos)) continue;
                if (encontrados.Any(e => e.Item2.Numero == datos.Numero)) continue;

                encontrados.Add((pagina.Pagina, datos));

                if (codigo is { RotacionGrados: { } grados, Caja: { } caja })
                {
                    geometrias[pagina.Pagina] = new GeometriaQr(grados, caja, pagina.Ancho);
                }
            }

            if (encontrados.Count > 0) break;
        }

        return (encontrados, geometrias);
    }

    /// <summary>
    /// Pasa el OCR directamente sobre las páginas ya rasterizadas, parando en cuanto
    /// se identifique el bloque MRZ o la CURP.
    /// </summary>
    private async Task<List<(int Pagina, string[] Lineas, OrigenDato Origen)>> LeerMrzConPaginasAsync(
        IReadOnlyList<ImagenPagina> paginas, List<string> textoAcumulado, IReadOnlyDictionary<int, GeometriaQr> geometrias,
        CancellationToken ct)
    {
        var resultado = new List<(int, string[], OrigenDato)>();
        var peticion = new OcrPeticion(_opciones.Ocr.Idioma, ListaBlanca());
        var preproceso = new OpcionesPreproceso(
            _opciones.Ocr.CorregirInclinacion,
            _opciones.Ocr.InclinacionMaximaGrados,
            _opciones.Ocr.Binarizar);

        foreach (var original in paginas)
        {
            ct.ThrowIfCancellationRequested();

            var geometria = geometrias.TryGetValue(original.Pagina, out var g) ? g : null;
            var cuadrante = CuadranteDeGiro(geometria);

            var pagina = cuadrante is > 0
                ? OrientacionPagina.Girar(original, -cuadrante.Value) ?? original
                : original;

            var giroCiego = cuadrante is null;

            // Intento 0: la banda de la MRZ, deducida de donde esta el QR.
            var deBanda = await PorBandaAsync(pagina, geometria, cuadrante, peticion, preproceso,
                textoAcumulado, ct).ConfigureAwait(false);

            if (TieneDatosUtilesMrz(deBanda))
            {
                foreach (var bloque in deBanda) resultado.Add((original.Pagina, bloque, OrigenDato.Ocr));
                continue;
            }

            // Intento 1: La pagina completa
            var porPagina = await PorPaginaCompletaAsync(pagina, peticion, preproceso, giroCiego, textoAcumulado, ct)
                .ConfigureAwait(false);

            IReadOnlyList<string[]> elegido;

            if (TieneDatosUtilesMrz(porPagina))
            {
                elegido = porPagina;
            }
            else
            {
                var tieneCurp = textoAcumulado.Any(t => CurpEstructura.Buscar(t).Count > 0);
                if (tieneCurp || !_opciones.Ocr.RecortarRegiones)
                {
                    elegido = porPagina;
                }
                else
                {
                    var porRegiones = await PorRegionesAsync(
                        pagina, peticion, preproceso, giroCiego, textoAcumulado, ct).ConfigureAwait(false);

                    elegido = porRegiones.Count > 0 ? porRegiones : porPagina;
                }
            }

            foreach (var bloque in elegido) resultado.Add((original.Pagina, bloque, OrigenDato.Ocr));
        }

        return resultado;
    }

    /// <summary>
    /// Cuantos grados hay que girar la pagina para que la credencial quede derecha, redondeado
    /// al cuadrante mas cercano.
    ///
    /// SOLO EL CUADRANTE, y la inclinacion fina que sobra se descarta a proposito: ver la nota
    /// de <see cref="OcrIneOpciones.CorregirInclinacion"/>, donde esta medido por que imponerle
    /// al preprocesador el angulo exacto del QR sale PEOR que dejarlo estimar.
    ///
    /// Girar 90, 180 o 270 grados reordena pixeles y no interpola ninguno, asi que es gratis en
    /// calidad; enderezar un angulo cualquiera remuestrea la imagen entera.
    ///
    /// null cuando en esa pagina no se leyo ningun QR del INE. Es distinto de saber que esta
    /// derecha: significa que no se sabe nada y hay que seguir probando a ciegas.
    /// </summary>
    private static int? CuadranteDeGiro(GeometriaQr? geometria)
        => geometria is null
            ? null
            : (((int)Math.Round(geometria.Rotacion / 90.0) * 90 % 360) + 360) % 360;

    /// <summary>
    /// Lo que se sabe de la credencial por haber leido su QR: como esta girada, donde cae el
    /// simbolo y sobre que ancho de pagina se midio, que es lo que permite escalar la caja a
    /// la resolucion de trabajo del OCR.
    /// </summary>
    private sealed record GeometriaQr(double Rotacion, CajaCodigo Caja, int AnchoPagina);

    /// <summary>
    /// OCR de la banda donde deberia estar la MRZ segun la posicion del QR.
    ///
    /// SOLO SE INTENTA CON LA CREDENCIAL DERECHA. Si hubo que girar un cuadrante, la caja del
    /// QR quedo expresada en las coordenadas de ANTES del giro y ya no señala donde se cree:
    /// habria que rotarla tambien, y por dos documentos de 41 no compensa la aritmetica. Esos
    /// siguen por el camino de siempre.
    ///
    /// Se exige que los digitos verificadores cuadren para dar la banda por buena. Un bloque
    /// dudoso salido de aqui no se conserva: puede ser que la banda estuviera mal puesta y
    /// haya recortado media MRZ, y el resto del proceso todavia tiene que intentarlo entero.
    /// </summary>
    private async Task<IReadOnlyList<string[]>> PorBandaAsync(
        ImagenPagina pagina, GeometriaQr? geometria, int? cuadrante, OcrPeticion peticion,
        OpcionesPreproceso preproceso, List<string> textoAcumulado, CancellationToken ct)
    {
        if (geometria is null || cuadrante != 0) return Array.Empty<string[]>();
        if (!_opciones.Ocr.BandaMrz.Habilitada) return Array.Empty<string[]>();

        var banda = RecorteCredencial.BandaMrz(
            pagina, geometria.Caja, pagina.Ancho / (double)geometria.AnchoPagina,
            _opciones.Ocr.BandaMrz);

        return banda is null
            ? Array.Empty<string[]>()
            : await OcrDe(banda, peticion, preproceso, true, textoAcumulado, ct).ConfigureAwait(false);
    }

    /// <summary>true si alguno de los bloques trae los cuatro digitos verificadores en regla.</summary>
    private static bool AlgunoCuadra(IReadOnlyList<string[]> bloques)
        => bloques.Any(b => MrzTd1.Parsear(b)?.TodoValido == true);

    /// <summary>true si alguno de los bloques contiene nombre, paterno o datos de identificación aprovechables.</summary>
    private static bool TieneDatosUtilesMrz(IReadOnlyList<string[]> bloques)
    {
        if (bloques.Count == 0) return false;
        foreach (var b in bloques)
        {
            var d = MrzTd1.Parsear(b);
            if (d is not null && (!string.IsNullOrWhiteSpace(d.Nombres) ||
                                  !string.IsNullOrWhiteSpace(d.ApellidoPaterno) ||
                                  !string.IsNullOrWhiteSpace(d.NumeroIdentificacion) ||
                                  d.DocumentoValido || d.CompuestoValido || d.TodoValido))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// OCR de cada region con tinta de la pagina, con su reintento girado.
    ///
    /// NO PARA EN LA PRIMERA REGION QUE DE ALGO: devuelve los bloques de todas. Una hoja
    /// puede traer el frente y el reverso, o dos credenciales, y quedarse con la primera
    /// descartaria la segunda en silencio, que es justo el fallo que nadie detecta hasta
    /// que ya hay datos mal capturados.
    /// </summary>
    private async Task<IReadOnlyList<string[]>> PorRegionesAsync(
        ImagenPagina pagina, OcrPeticion peticion, OpcionesPreproceso preproceso, bool giroCiego,
        List<string> textoAcumulado, CancellationToken ct)
    {
        if (!_opciones.Ocr.RecortarRegiones) return Array.Empty<string[]>();

        var bloques = new List<string[]>();

        foreach (var region in RecorteCredencial.Regiones(pagina, _opciones.Ocr))
        {
            ct.ThrowIfCancellationRequested();

            var deRegion = await OcrDe(region, peticion, preproceso, true, textoAcumulado, ct)
                .ConfigureAwait(false);

            if (deRegion.Count == 0 && giroCiego && _opciones.Ocr.ReintentarGirado)
            {
                var girada = OrientacionPagina.Girar(region, 180);
                if (girada is not null)
                {
                    deRegion = await OcrDe(girada, peticion, preproceso, true, textoAcumulado, ct)
                        .ConfigureAwait(false);
                }
            }

            bloques.AddRange(deRegion);
        }

        return bloques;
    }

    /// <summary>
    /// OCR de la pagina tal cual y, si no aparece nada, de la pagina girada media vuelta.
    ///
    /// El giro existe porque quien copia una credencial deja el anverso derecho y el reverso
    /// boca abajo en la misma hoja, y entonces la MRZ sale ilegible aunque la imagen sea
    /// perfecta para una persona.
    ///
    /// Es el camino de cuando NO se sabe la orientacion. Si el QR la dijo, la pagina llega ya
    /// enderezada y este reintento se salta: sobre un lote real de campo, 39 de 41 credenciales
    /// estaban derechas, y en todas ellas girar y repetir el OCR era trabajo tirado que solo se
    /// pagaba en los documentos que ya iban mal.
    /// </summary>
    private async Task<IReadOnlyList<string[]>> PorPaginaCompletaAsync(
        ImagenPagina pagina, OcrPeticion peticion, OpcionesPreproceso preproceso, bool giroCiego,
        List<string> textoAcumulado, CancellationToken ct)
    {
        var bloques = await OcrDe(pagina, peticion, preproceso, false, textoAcumulado, ct)
            .ConfigureAwait(false);

        if (bloques.Count > 0 || !giroCiego || !_opciones.Ocr.ReintentarGirado) return bloques;

        var girada = OrientacionPagina.Girar(pagina, 180);
        return girada is null
            ? bloques
            : await OcrDe(girada, peticion, preproceso, false, textoAcumulado, ct).ConfigureAwait(false);
    }

    /// <summary>Preprocesa, pasa el OCR y devuelve los bloques de MRZ que aparezcan.</summary>
    private async Task<IReadOnlyList<string[]>> OcrDe(
        ImagenPagina imagen, OcrPeticion peticion, OpcionesPreproceso preproceso, bool recortada,
        List<string> textoAcumulado, CancellationToken ct)
    {
        // El preproceso (gris, enderezado) se hace UNA vez y se reutiliza para todos los
        // modos: es lo caro de este metodo, y no depende de como se segmente despues.
        var preparada = _preprocesador.Preparar(imagen, preproceso);

        foreach (var modo in ModosSegmentacion(recortada))
        {
            ct.ThrowIfCancellationRequested();

            var lectura = await _ocr.ReconocerAsync(preparada, peticion with { Segmentacion = modo }, ct)
                .ConfigureAwait(false);
            textoAcumulado.Add(lectura.Texto);

            var bloques = MrzTd1.Buscar(lectura.Texto);
            if (bloques.Count > 0) return bloques;
        }

        return Array.Empty<string[]>();
    }

    /// <summary>
    /// Modos de segmentacion a probar, en orden, parando en el primero que encuentre la MRZ.
    ///
    /// POR QUE HAY MAS DE UNO. El analisis automatico de Tesseract busca la estructura de
    /// una pagina de texto y descarta como ruido lo que no se le parece. Una tarjeta suelta
    /// en una hoja casi vacia entra justo en ese caso: el motor no devuelve la MRZ porque no
    /// llega a intentar leerla. Medido sobre los 16 documentos del lote real que no daban
    /// MRZ de ninguna manera (ninguna resolucion, ninguna orientacion, ningun recorte):
    ///
    ///     Automatica       0 / 16
    ///     BloqueUnico      7 / 16
    ///     TextoDisperso    0 / 16
    ///
    /// TextoDisperso no esta en la lista por ese cero: cuesta una pasada de OCR por imagen y
    /// no recupero ni un documento.
    ///
    /// EL ORDEN DEPENDE DE SI LA IMAGEN ES UN RECORTE. Sobre la pagina completa va primero
    /// Automatica, que es la que resolvia los documentos faciles. Sobre un recorte va
    /// primero BloqueUnico, porque un recorte ES un bloque de texto suelto y es justo el
    /// caso donde el analisis automatico no encontro nada nunca. Ahora que los recortes se
    /// intentan antes que la pagina, ese orden se paga en todos los documentos.
    /// </summary>
    private IReadOnlyList<ModoSegmentacion> ModosSegmentacion(bool recortada)
    {
        var modos = _opciones.Ocr.ModosSegmentacion is { Length: > 0 } configurados
            ? configurados.Distinct().ToArray()
            : OcrIneOpciones.ModosSegmentacionPorDefecto;

        // OrderBy es estable, asi que el resto de la lista conserva el orden configurado.
        return recortada
            ? modos.OrderBy(m => m == ModoSegmentacion.BloqueUnico ? 0 : 1).ToArray()
            : modos;
    }

    /// <summary>
    /// Empareja lo leido del QR con lo leido de la MRZ por numero de identificacion, y
    /// construye una credencial por cada documento distinto.
    ///
    /// El emparejado va por numero y no por pagina a proposito: con las dos caras en la
    /// misma hoja, el QR y la MRZ de una misma credencial caen en la misma pagina que los
    /// de la otra, y la unica forma fiable de saber que va con que es el propio numero.
    ///
    /// Lo que sobra de cada lado se devuelve igualmente como credencial incompleta. Un
    /// reverso ilegible del que solo salio el QR sigue dando el numero, que es el dato que
    /// se pide; descartarlo por no tener nombre seria peor que devolverlo con su confianza
    /// baja y sus verificaciones sin evaluar.
    /// </summary>
    private List<CredencialLeida> Emparejar(
        List<(int Pagina, DatosQrIne Datos)> porQr,
        List<(int Pagina, string[] Lineas, OrigenDato Origen)> bloques,
        CamposCurp camposImpresos,
        string textoTotal,
        List<string> advertencias)
    {
        var credenciales = new List<CredencialLeida>();
        var qrUsados = new HashSet<int>();

        foreach (var (pagina, lineas, origen) in bloques)
        {
            var (desglose, correccion) = ParsearConCorreccion(lineas);
            if (desglose is null) continue;

            var indiceQr = porQr.FindIndex(q =>
                q.Datos.Numero is not null && q.Datos.Numero == desglose.NumeroIdentificacion);

            DatosQrIne? qr = null;
            if (indiceQr >= 0)
            {
                qr = porQr[indiceQr].Datos;
                qrUsados.Add(indiceQr);
            }
            else if (porQr.Count == 1 && bloques.Count == 1)
            {
                qr = porQr[0].Datos;
                qrUsados.Add(0);
            }

            credenciales.Add(Construir(desglose, correccion, qr, origen, pagina, camposImpresos, textoTotal));
        }

        for (var i = 0; i < porQr.Count; i++)
        {
            if (qrUsados.Contains(i)) continue;
            credenciales.Add(Construir(null, null, porQr[i].Datos, OrigenDato.Qr, porQr[i].Pagina, camposImpresos, textoTotal));
        }

        // Si no se detectaron credenciales por QR ni MRZ, pero el documento tiene CURP o Nombre impreso (anverso):
        if (credenciales.Count == 0 && (camposImpresos.Curp.TieneValor || camposImpresos.Nombres.TieneValor))
        {
            var credencialAnverso = ConstruirAnverso(camposImpresos, textoTotal);
            credenciales.Add(credencialAnverso);
        }

        if (credenciales.Count > 1)
        {
            advertencias.Add(
                $"Se detectaron {credenciales.Count} credenciales en el mismo archivo. " +
                "Revise cada una por separado antes de usar los datos.");
        }

        return credenciales;
    }

    private static CredencialLeida ConstruirAnverso(CamposCurp camposImpresos, string textoTotal)
    {
        var campos = new CamposIne();
        var advertencias = new List<string>();

        if (camposImpresos.Curp.TieneValor)
        {
            campos.Curp = CampoIne.De(camposImpresos.Curp.Valor, camposImpresos.Curp.Confianza, camposImpresos.Curp.Origen, camposImpresos.Curp.TextoCrudo);
            if (camposImpresos.Curp.Valor?.Length >= 11)
            {
                campos.ClaveVinculacion = CampoIne.De(camposImpresos.Curp.Valor.Substring(0, 11), camposImpresos.Curp.Confianza, camposImpresos.Curp.Origen);
            }
        }

        if (camposImpresos.Nombres.TieneValor)
            campos.Nombres = CampoIne.De(camposImpresos.Nombres.Valor, camposImpresos.Nombres.Confianza, camposImpresos.Nombres.Origen);
        if (camposImpresos.ApellidoPaterno.TieneValor)
            campos.ApellidoPaterno = CampoIne.De(camposImpresos.ApellidoPaterno.Valor, camposImpresos.ApellidoPaterno.Confianza, camposImpresos.ApellidoPaterno.Origen);
        if (camposImpresos.ApellidoMaterno.TieneValor)
            campos.ApellidoMaterno = CampoIne.De(camposImpresos.ApellidoMaterno.Valor, camposImpresos.ApellidoMaterno.Confianza, camposImpresos.ApellidoMaterno.Origen);

        if (camposImpresos.FechaNacimiento.TieneValor)
            campos.FechaNacimiento = CampoIne.De(camposImpresos.FechaNacimiento.Valor, camposImpresos.FechaNacimiento.Confianza, camposImpresos.FechaNacimiento.Origen);
        if (camposImpresos.Sexo.TieneValor)
            campos.Sexo = CampoIne.De(camposImpresos.Sexo.Valor, camposImpresos.Sexo.Confianza, camposImpresos.Sexo.Origen);

        CompletarNombresAnverso(textoTotal, campos);

        var tieneNombre = campos.Nombres.TieneValor || campos.ApellidoPaterno.TieneValor;
        var estado = (campos.Curp.TieneValor && tieneNombre)
            ? EstadoLectura.Valido
            : EstadoLectura.RequiereRevision;

        if (!campos.Curp.TieneValor)
        {
            advertencias.Add("No se localizo la CURP en el anverso de la credencial.");
        }
        if (!tieneNombre)
        {
            advertencias.Add("No se localizaron los nombres en el anverso de la credencial.");
        }

        return new CredencialLeida
        {
            Estado = estado,
            ConfianzaGlobal = estado == EstadoLectura.Valido ? 0.95 : 0.60,
            Campos = campos,
            Verificaciones = Array.Empty<VerificacionIne>(),
            Pagina = 1,
            Advertencias = advertencias
        };
    }

    /// <summary>
    /// Parsea un bloque y, si algun digito verificador no cuadra, intenta repararlo.
    /// La correccion solo se acepta si despues de aplicarla cuadra TODO, incluido el
    /// digito compuesto: una reparacion que arregla un campo y rompe el conjunto no es
    /// una reparacion.
    /// </summary>
    private (MrzTd1Desglose? Desglose, CorreccionChecksum? Correccion) ParsearConCorreccion(string[] lineas)
    {
        var desglose = MrzTd1.Parsear(lineas);
        if (desglose is null || desglose.TodoValido) return (desglose, null);

        var reparadas = MrzCorrector.Reparar(lineas, _opciones.Correccion, out var hubo);
        if (!hubo) return (desglose, null);

        var reparado = MrzTd1.Parsear(reparadas);
        if (reparado is null || !reparado.TodoValido) return (desglose, null);

        return (reparado, new CorreccionChecksum
        {
            Original = string.Join(" | ", lineas),
            Candidatos = new[] { string.Join(" | ", reparadas) },
            CorregidoAutomaticamente = true,
        });
    }

    // ---------------------------------------------------------------------------------
    private CredencialLeida Construir(
        MrzTd1Desglose? mrz, CorreccionChecksum? correccion, DatosQrIne? qr, OrigenDato origenMrz, int pagina,
        CamposCurp camposImpresos, string textoTotal)
    {
        var u = _opciones.Umbrales;
        var campos = new CamposIne();
        var advertencias = new List<string>();

        var confianzaMrz = mrz is null
            ? 0.0
            : correccion is not null ? u.ConfianzaTrasCorreccion
            : mrz.TodoValido ? u.ConfianzaMrzValida
            : u.ConfianzaMrzInvalida;

        if (qr is not null)
        {
            campos.Numero = CampoIne.De(qr.Numero, u.ConfianzaQr, OrigenDato.Qr);
            campos.Cic = CampoIne.De(qr.Cic, u.ConfianzaQr, OrigenDato.Qr);
            campos.FechaEmision = CampoIne.De(
                qr.FechaEmision?.ToString("yyyy-MM-dd"), u.ConfianzaQr, OrigenDato.Qr);
            campos.Folio = CampoIne.De(qr.Folio, u.ConfianzaQr, OrigenDato.Qr);
        }

        if (mrz is not null)
        {
            if (!campos.Numero.TieneValor)
                campos.Numero = CampoIne.De(mrz.NumeroIdentificacion, confianzaMrz, origenMrz, mrz.Linea1);

            if (!campos.Cic.TieneValor)
                campos.Cic = CampoIne.De(mrz.NumeroDocumento, confianzaMrz, origenMrz, mrz.Linea1);

            campos.Nombres = CampoIne.De(mrz.Nombres, confianzaMrz, origenMrz, mrz.Linea3);
            campos.ApellidoPaterno = CampoIne.De(mrz.ApellidoPaterno, confianzaMrz, origenMrz, mrz.Linea3);
            campos.ApellidoMaterno = CampoIne.De(mrz.ApellidoMaterno, confianzaMrz, origenMrz, mrz.Linea3);
            campos.FechaVencimiento = CampoIne.De(
                mrz.FechaVencimiento?.ToString("yyyy-MM-dd"), confianzaMrz, origenMrz, mrz.FechaVencimientoCruda);
            campos.FechaNacimiento = CampoIne.De(
                mrz.FechaNacimiento?.ToString("yyyy-MM-dd"), confianzaMrz, origenMrz, mrz.FechaNacimientoCruda);
            campos.Sexo = CampoIne.De(mrz.Sexo.ToString(), confianzaMrz, origenMrz);

            campos.ClaveVinculacion = CampoIne.De(
                ClaveVinculacion(mrz), confianzaMrz, origenMrz, mrz.Linea3);
        }

        // Asignar CURP:
        if (camposImpresos.Curp.TieneValor)
        {
            campos.Curp = CampoIne.De(camposImpresos.Curp.Valor, camposImpresos.Curp.Confianza, camposImpresos.Curp.Origen, camposImpresos.Curp.TextoCrudo);
        }
        else if (campos.ClaveVinculacion.TieneValor)
        {
            campos.Curp = CampoIne.De(campos.ClaveVinculacion.Valor, campos.ClaveVinculacion.Confianza, campos.ClaveVinculacion.Origen, campos.ClaveVinculacion.TextoCrudo);
        }

        // Si los nombres no vinieron de la MRZ, intentar desde camposImpresos o texto del anverso
        if (!campos.Nombres.TieneValor && camposImpresos.Nombres.TieneValor)
            campos.Nombres = CampoIne.De(camposImpresos.Nombres.Valor, camposImpresos.Nombres.Confianza, camposImpresos.Nombres.Origen);
        if (!campos.ApellidoPaterno.TieneValor && camposImpresos.ApellidoPaterno.TieneValor)
            campos.ApellidoPaterno = CampoIne.De(camposImpresos.ApellidoPaterno.Valor, camposImpresos.ApellidoPaterno.Confianza, camposImpresos.ApellidoPaterno.Origen);
        if (!campos.ApellidoMaterno.TieneValor && camposImpresos.ApellidoMaterno.TieneValor)
            campos.ApellidoMaterno = CampoIne.De(camposImpresos.ApellidoMaterno.Valor, camposImpresos.ApellidoMaterno.Confianza, camposImpresos.ApellidoMaterno.Origen);

        CompletarNombresAnverso(textoTotal, campos);

        // Ultimo recurso para la fecha de vencimiento
        if (!campos.FechaVencimiento.TieneValor
            && _opciones.Ocr.EstimarVencimientoDesdeEmision
            && qr?.FechaEmision is { } emision)
        {
            campos.FechaVencimiento = CampoIne.De(
                new DateTime(emision.Year + 10, 12, 31).ToString("yyyy-MM-dd"),
                u.ConfianzaVencimientoEstimado, OrigenDato.Qr);

            advertencias.Add(
                "La fecha de vencimiento no se leyo del documento: esta DEDUCIDA de la fecha de " +
                "emision del QR, suponiendo diez anos de vigencia.");
        }

        var verificaciones = Verificar(mrz, qr, campos);

        if (correccion is not null)
        {
            advertencias.Add(
                "La zona de lectura mecanica traia caracteres mal reconocidos y se corrigieron " +
                "contra sus digitos verificadores.");
        }

        if (mrz is null && !campos.Nombres.TieneValor)
        {
            advertencias.Add(
                "Solo se pudo leer el codigo QR: no se localizo la zona de lectura mecanica. " +
                "El numero de identificacion es fiable, pero el nombre no se pudo obtener.");
        }

        if (mrz?.FechaVencimiento is { } vence && vence.Date < DateTime.Today)
        {
            advertencias.Add($"La credencial esta VENCIDA desde el {vence:dd/MM/yyyy}.");
        }

        if (verificaciones.Any(x =>
                x.Codigo == CodigoVerificacionIne.PaisEmisor && x.Resultado == ResultadoVerificacion.Falla))
        {
            advertencias.Add(
                "El tipo de documento o el pais emisor no coinciden con los de una credencial del INE. " +
                "Esos campos no tienen digito verificador, asi que puede ser un fallo de lectura, " +
                "pero conviene confirmar que el documento es una credencial para votar.");
        }

        var confianzaGlobal = ConfianzaGlobal(campos, verificaciones);

        return new CredencialLeida
        {
            Estado = Clasificar(confianzaGlobal, verificaciones, mrz, campos),
            ConfianzaGlobal = confianzaGlobal,
            Campos = campos,
            Verificaciones = verificaciones,
            Mrz = mrz,
            Correccion = correccion,
            Pagina = pagina,
            Advertencias = advertencias,
        };
    }

    /// <summary>
    /// Prefijo de 11 caracteres de la CURP del titular: 4 iniciales + AAMMDD + sexo.
    ///
    /// El sexo no se traduce: el INE ya escribe 'H'/'M' en la MRZ, que es la misma
    /// convencion que usa la CURP. Es una coincidencia util (ICAO especifica M/F) y por
    /// eso se apoya en ella con una comprobacion explicita en vez de darla por supuesta.
    ///
    /// Devuelve null en cuanto falta cualquier pieza. Media clave no sirve para buscar y
    /// rellenar los huecos con X invitaria a tratarla como si estuviera completa.
    /// </summary>
    private static string? ClaveVinculacion(MrzTd1Desglose mrz)
    {
        if (mrz.FechaNacimientoCruda.Length != 6) return null;
        if (mrz.Sexo != 'H' && mrz.Sexo != 'M') return null;

        var iniciales = SeparadorNombre.ClaveInicial(
            mrz.Nombres, mrz.ApellidoPaterno, mrz.ApellidoMaterno);

        return iniciales is null ? null : iniciales + mrz.FechaNacimientoCruda + mrz.Sexo;
    }

    private static void CompletarNombresAnverso(string texto, CamposIne campos)
    {
        if (string.IsNullOrWhiteSpace(texto)) return;
        if (campos.Nombres.TieneValor && campos.ApellidoPaterno.TieneValor) return;

        var lineas = texto.Split('\n')
            .Select(l => l.Trim())
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .ToList();

        var indiceNombre = lineas.FindIndex(l =>
            l.Equals("NOMBRE", StringComparison.OrdinalIgnoreCase) ||
            l.Equals("NOMBRES", StringComparison.OrdinalIgnoreCase) ||
            l.StartsWith("NOMBRE:", StringComparison.OrdinalIgnoreCase) ||
            l.StartsWith("NOMBRE(S)", StringComparison.OrdinalIgnoreCase));

        if (indiceNombre < 0) return;

        string[] palabrasCorte = { "DOMICILIO", "CLAVE", "ELECTOR", "CURP", "SEXO", "FECHA", "NACIMIENTO", "SECCION", "VIGENCIA", "EMISION", "ESTADO", "MUNICIPIO", "LOCALIDAD" };

        var lineasNombre = new List<string>();
        for (var i = indiceNombre + 1; i < lineas.Count && lineasNombre.Count < 3; i++)
        {
            var l = lineas[i];
            if (palabrasCorte.Any(p => l.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0))
                break;
            lineasNombre.Add(l);
        }

        if (lineasNombre.Count == 3)
        {
            if (!campos.ApellidoPaterno.TieneValor)
                campos.ApellidoPaterno = CampoIne.De(lineasNombre[0], 0.90, OrigenDato.Ocr, lineasNombre[0]);
            if (!campos.ApellidoMaterno.TieneValor)
                campos.ApellidoMaterno = CampoIne.De(lineasNombre[1], 0.90, OrigenDato.Ocr, lineasNombre[1]);
            if (!campos.Nombres.TieneValor)
                campos.Nombres = CampoIne.De(lineasNombre[2], 0.90, OrigenDato.Ocr, lineasNombre[2]);
        }
        else if (lineasNombre.Count == 2)
        {
            if (!campos.ApellidoPaterno.TieneValor)
                campos.ApellidoPaterno = CampoIne.De(lineasNombre[0], 0.90, OrigenDato.Ocr, lineasNombre[0]);
            if (!campos.Nombres.TieneValor)
                campos.Nombres = CampoIne.De(lineasNombre[1], 0.90, OrigenDato.Ocr, lineasNombre[1]);
        }
        else if (lineasNombre.Count == 1)
        {
            var nombreCompleto = lineasNombre[0];
            if (campos.Curp.TieneValor)
            {
                var partido = SeparadorNombre.Separar(nombreCompleto, campos.Curp.Valor);
                if (partido is not null)
                {
                    if (!campos.Nombres.TieneValor)
                        campos.Nombres = CampoIne.De(partido.Nombres, 0.90, OrigenDato.Ocr, nombreCompleto);
                    if (!campos.ApellidoPaterno.TieneValor)
                        campos.ApellidoPaterno = CampoIne.De(partido.Paterno, 0.90, OrigenDato.Ocr, nombreCompleto);
                    if (!campos.ApellidoMaterno.TieneValor && !string.IsNullOrWhiteSpace(partido.Materno))
                        campos.ApellidoMaterno = CampoIne.De(partido.Materno, 0.90, OrigenDato.Ocr, nombreCompleto);
                    return;
                }
            }

            var partes = nombreCompleto.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length >= 3)
            {
                if (!campos.ApellidoPaterno.TieneValor)
                    campos.ApellidoPaterno = CampoIne.De(partes[0], 0.85, OrigenDato.Ocr, nombreCompleto);
                if (!campos.ApellidoMaterno.TieneValor)
                    campos.ApellidoMaterno = CampoIne.De(partes[1], 0.85, OrigenDato.Ocr, nombreCompleto);
                if (!campos.Nombres.TieneValor)
                    campos.Nombres = CampoIne.De(string.Join(" ", partes.Skip(2)), 0.85, OrigenDato.Ocr, nombreCompleto);
            }
            else if (partes.Length == 2)
            {
                if (!campos.ApellidoPaterno.TieneValor)
                    campos.ApellidoPaterno = CampoIne.De(partes[0], 0.85, OrigenDato.Ocr, nombreCompleto);
                if (!campos.Nombres.TieneValor)
                    campos.Nombres = CampoIne.De(partes[1], 0.85, OrigenDato.Ocr, nombreCompleto);
            }
            else if (partes.Length == 1 && !campos.Nombres.TieneValor)
            {
                campos.Nombres = CampoIne.De(partes[0], 0.85, OrigenDato.Ocr, nombreCompleto);
            }
        }
    }

    /// <summary>Las 8 verificaciones. Se devuelven todas, siempre, evaluables o no.</summary>
    private static IReadOnlyList<VerificacionIne> Verificar(MrzTd1Desglose? mrz, DatosQrIne? qr, CamposIne campos)
    {
        var v = new List<VerificacionIne>();

        if (mrz is null)
        {
            foreach (var codigo in new[]
                     {
                         CodigoVerificacionIne.EstructuraMrz, CodigoVerificacionIne.DigitoDocumento,
                         CodigoVerificacionIne.DigitoNacimiento, CodigoVerificacionIne.DigitoVencimiento,
                         CodigoVerificacionIne.DigitoCompuesto, CodigoVerificacionIne.PaisEmisor,
                     })
            {
                v.Add(VerificacionIne.NoEvaluable(codigo, "No se localizo la zona de lectura mecanica."));
            }
        }
        else
        {
            v.Add(VerificacionIne.Pasa(CodigoVerificacionIne.EstructuraMrz, "3 lineas de 30 caracteres."));

            v.Add(Comprobar(CodigoVerificacionIne.DigitoDocumento, mrz.DocumentoValido,
                $"Numero de documento {mrz.NumeroDocumento}, digito {mrz.DigitoDocumento}."));
            v.Add(Comprobar(CodigoVerificacionIne.DigitoNacimiento, mrz.NacimientoValido,
                $"Fecha de nacimiento {mrz.FechaNacimientoCruda}, digito {mrz.DigitoNacimiento}."));
            v.Add(Comprobar(CodigoVerificacionIne.DigitoVencimiento, mrz.VencimientoValido,
                $"Fecha de vencimiento {mrz.FechaVencimientoCruda}, digito {mrz.DigitoVencimiento}."));
            v.Add(Comprobar(CodigoVerificacionIne.DigitoCompuesto, mrz.CompuestoValido,
                "Cubre los datos opcionales, donde va el numero de identificacion."));

            // Estos tres campos son los unicos de la MRZ que no cubre ningun digito
            // verificador: el compuesto empieza en la posicion 6 de la linea 1. Por eso se
            // comparan tolerando las confusiones tipicas del OCR ("1DMEX" por "IDMEX"),
            // que aqui no hay checksum que las delate ni que las corrija.
            var emisorCorrecto =
                MrzCorrector.NormalizarAlfabetico(mrz.TipoDocumento).StartsWith("I", StringComparison.Ordinal) &&
                MrzCorrector.NormalizarAlfabetico(mrz.EstadoEmisor).Equals("MEX", StringComparison.Ordinal) &&
                MrzCorrector.NormalizarAlfabetico(mrz.Nacionalidad).Equals("MEX", StringComparison.Ordinal);

            v.Add(Comprobar(CodigoVerificacionIne.PaisEmisor, emisorCorrecto,
                $"Tipo {mrz.TipoDocumento}, emisor {mrz.EstadoEmisor}, nacionalidad {mrz.Nacionalidad}."));
        }

        // La unica que cruza dos fuentes independientes.
        if (mrz?.NumeroIdentificacion is { } numeroMrz && qr?.Numero is { } numeroQr)
        {
            v.Add(Comprobar(CodigoVerificacionIne.NumeroCoincideQr,
                string.Equals(numeroMrz, numeroQr, StringComparison.Ordinal),
                $"MRZ {numeroMrz} contra QR {numeroQr}."));
        }
        else
        {
            v.Add(VerificacionIne.NoEvaluable(CodigoVerificacionIne.NumeroCoincideQr,
                "Solo se pudo leer una de las dos fuentes, asi que no hay nada que cruzar."));
        }

        if (mrz?.FechaVencimiento is { } vence)
        {
            v.Add(Comprobar(CodigoVerificacionIne.VigenciaVigente, vence.Date >= DateTime.Today,
                $"Vence el {vence:yyyy-MM-dd}."));
        }
        else
        {
            v.Add(VerificacionIne.NoEvaluable(CodigoVerificacionIne.VigenciaVigente,
                "No se pudo leer la fecha de vencimiento."));
        }

        return v;
    }

    private static VerificacionIne Comprobar(CodigoVerificacionIne codigo, bool pasa, string detalle)
        => pasa ? VerificacionIne.Pasa(codigo, detalle) : VerificacionIne.Falla(codigo, detalle);

    /// <summary>
    /// Confianza global: la media de la de los campos con valor, penalizada por cada
    /// verificacion que falla.
    ///
    /// La penalizacion es contundente a proposito. Un digito verificador que no cuadra no
    /// es "un poco menos fiable": es la prueba de que algo se leyo mal, y el documento
    /// tiene que caer por debajo del umbral de Valido aunque los campos se hayan leido con
    /// buena confianza aparente.
    /// </summary>
    private double ConfianzaGlobal(CamposIne campos, IReadOnlyList<VerificacionIne> verificaciones)
    {
        var conValor = campos.Todos().Where(c => c.Campo.TieneValor).ToList();
        if (conValor.Count == 0) return 0.0;

        var media = conValor.Average(c => c.Campo.Confianza);
        var fallos = verificaciones.Count(x => x.Resultado == ResultadoVerificacion.Falla);

        return Math.Clamp(media - (fallos * 0.15), 0.0, 1.0);
    }

    /// <summary>
    /// Verificaciones cuyo fallo es prueba de que la lectura esta corrompida, y que por
    /// tanto descalifican el documento.
    ///
    /// Las que NO estan aqui fallan sin descalificar, y cada una por su motivo:
    ///
    ///   - PaisEmisor cae sobre los tres unicos campos de la MRZ que ningun digito
    ///     verificador cubre, leidos por OCR. Un desliz ahi no dice nada del resto de la
    ///     lectura, y es mucho mas debil que el hecho de que los cuatro digitos cuadren.
    ///   - VigenciaVigente no habla de la lectura, habla del mundo: que la credencial este
    ///     caducada no significa que se haya leido mal. EstadoLectura clasifica la LECTURA,
    ///     igual que en el lector de CURP. Una credencial caducada bien leida es una
    ///     lectura valida de un documento caducado, y quien decide que hacer con eso es el
    ///     usuario, que lo ve en la verificacion y en la advertencia.
    /// </summary>
    private static readonly CodigoVerificacionIne[] VerificacionesDescalificantes =
    {
        CodigoVerificacionIne.EstructuraMrz,
        CodigoVerificacionIne.DigitoDocumento,
        CodigoVerificacionIne.DigitoNacimiento,
        CodigoVerificacionIne.DigitoVencimiento,
        CodigoVerificacionIne.DigitoCompuesto,
        CodigoVerificacionIne.NumeroCoincideQr,
    };

    private EstadoLectura Clasificar(
        double confianza, IReadOnlyList<VerificacionIne> verificaciones, MrzTd1Desglose? mrz, CamposIne campos)
    {
        var tieneNombreYCurp = campos.Curp.TieneValor && (campos.Nombres.TieneValor || campos.ApellidoPaterno.TieneValor);

        var descalifica = verificaciones.Any(v =>
            v.Resultado == ResultadoVerificacion.Falla && VerificacionesDescalificantes.Contains(v.Codigo));

        if (descalifica && !tieneNombreYCurp) return EstadoLectura.ErrorClaro;

        if (tieneNombreYCurp && confianza >= _opciones.Umbrales.ConfianzaMinimaRevision)
        {
            return EstadoLectura.Valido;
        }

        if (mrz is null && !tieneNombreYCurp) return EstadoLectura.RequiereRevision;

        if (confianza >= _opciones.Umbrales.ConfianzaMinimaValido) return EstadoLectura.Valido;
        return EstadoLectura.RequiereRevision;
    }

    // ---------------------------------------------------------------------------------
    private async Task<IReadOnlyList<ImagenPagina>> RasterizarAsync(byte[] bytes, int dpi, CancellationToken ct)
    {
        using var ms = new MemoryStream(bytes, writable: false);
        return await _rasterizador
            .RasterizarAsync(ms, dpi, _opciones.Entrada.PaginasMaximas, ct)
            .ConfigureAwait(false);
    }

    private string? ImagenDeSalida(ImagenPagina pagina)
        => _opciones.Salida.IncluirImagenPagina
            ? Convert.ToBase64String(
                _rasterizador.AJpeg(pagina, _opciones.Salida.AnchoMaximoImagen, _opciones.Salida.CalidadJpeg))
            : null;

    private string? ListaBlanca()
        => string.IsNullOrWhiteSpace(_opciones.Ocr.ListaBlancaMrz) ? null : _opciones.Ocr.ListaBlancaMrz;
}
