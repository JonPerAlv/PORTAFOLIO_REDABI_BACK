using System.Diagnostics;
using Microsoft.Extensions.Options;
using Redabi.Curp.Contratos;
using Redabi.Curp.Modelo;
using Redabi.Curp.Validacion;

namespace Redabi.Curp.Extraccion;

/// <summary>
/// Orquesta la cascada de extraccion y monta el resultado.
///
///   Ruta 1  QR           confianza 1.00
///   Ruta 2  texto nativo confianza 0.95
///   Ruta 3  OCR          confianza = la que reporte el motor
///   Ruta 4  vision        NO FUSIONA (ver abajo)
///
/// Se para en la primera ruta que da una CURP con digito verificador correcto. Cada
/// campo guarda de que ruta salio, asi que es normal que la CURP venga del QR y los
/// nombres del OCR en el mismo resultado: es informacion que hace falta para calibrar.
///
/// La ruta 4 esta fuera de la cascada y no compite por confianza con las otras tres:
/// se fusiona aparte y con reglas propias, en FusionadorVision. Solo entran campos que
/// el modelo declara haber leido del papel (nunca deducidos de la CURP), y solo para
/// rellenar huecos, con dos excepciones documentadas alli. Su lectura completa se
/// reporta ademas al lado, enfrentada con la local de antes de fusionar, para poder
/// seguir midiendo.
///
/// Garantia que se conserva: si la ruta 4 esta apagada, cae o no tiene credenciales, el
/// resultado de las rutas 1-3 es byte a byte el mismo. Lo que ya NO se promete, desde
/// que la fusion esta activa, es que la ruta 4 no cambie el resultado cuando funciona:
/// cambiarlo es justamente para lo que esta.
/// </summary>
public sealed class CurpDocumentReader : ICurpDocumentReader
{
    private const double ConfianzaQr = 1.00;
    private const double ConfianzaTextoNativo = 0.95;

    private readonly IPdfTextoNativo _textoNativo;
    private readonly IPdfRasterizador _rasterizador;
    private readonly ILectorQr _lectorQr;
    private readonly IPreprocesadorImagen _preprocesador;
    private readonly IOcrEngine _ocr;
    private readonly IReadOnlyList<IVerificadorExterno> _verificadoresExternos;
    private readonly IExtractorVision? _vision;
    private readonly CurpOpciones _opciones;
    private readonly ValidadorEntradaPdf _validador;
    private readonly ExtractorCamposImpresos _extractor = new();
    private readonly DetectorFrases _detectorFrases = new();
    private readonly SemaphoreSlim _limiteConcurrencia;

    public CurpDocumentReader(
        IPdfTextoNativo textoNativo,
        IPdfRasterizador rasterizador,
        ILectorQr lectorQr,
        IPreprocesadorImagen preprocesador,
        IOcrEngine ocr,
        IOptions<CurpOpciones> opciones,
        IEnumerable<IVerificadorExterno>? verificadoresExternos = null,
        IExtractorVision? vision = null)
        : this(textoNativo, rasterizador, lectorQr, preprocesador, ocr, opciones.Value, verificadoresExternos, vision)
    {
    }

    /// <summary>
    /// Constructor sin IOptions, para usar la libreria sin contenedor de inyeccion.
    /// El proyecto de consola lo usa asi.
    /// </summary>
    public CurpDocumentReader(
        IPdfTextoNativo textoNativo,
        IPdfRasterizador rasterizador,
        ILectorQr lectorQr,
        IPreprocesadorImagen preprocesador,
        IOcrEngine ocr,
        CurpOpciones opciones,
        IEnumerable<IVerificadorExterno>? verificadoresExternos = null,
        IExtractorVision? vision = null)
    {
        _textoNativo = textoNativo ?? throw new ArgumentNullException(nameof(textoNativo));
        _rasterizador = rasterizador ?? throw new ArgumentNullException(nameof(rasterizador));
        _lectorQr = lectorQr ?? throw new ArgumentNullException(nameof(lectorQr));
        _preprocesador = preprocesador ?? throw new ArgumentNullException(nameof(preprocesador));
        _ocr = ocr ?? throw new ArgumentNullException(nameof(ocr));
        _opciones = opciones ?? throw new ArgumentNullException(nameof(opciones));
        _verificadoresExternos = (verificadoresExternos ?? Enumerable.Empty<IVerificadorExterno>()).ToList();
        _vision = _opciones.Vision.Habilitada ? vision : null;

        _validador = new ValidadorEntradaPdf(_textoNativo);
        _limiteConcurrencia = new SemaphoreSlim(Math.Max(1, _opciones.Entrada.ConcurrenciaMaxima));
    }

    public async Task<CurpLecturaResultado> LeerAsync(Stream pdf, CancellationToken ct = default)
    {
        var cronometro = Stopwatch.StartNew();

        // El timeout se encadena al token de la peticion: cancela el que llegue antes.
        //
        // La ruta 4 suma su propio presupuesto en vez de gastar el de las rutas locales.
        // Sin esto la ruta de vision reduciria el tiempo disponible para el OCR y podria
        // hacer fallar por timeout documentos que hoy se leen bien: exactamente la
        // regresion que esta ruta no debe poder causar. Se cuenta dos veces porque son
        // dos llamadas posibles, lector y arbitro.
        var segundos = _opciones.Entrada.TimeoutSegundos
                       + (_vision is null ? 0 : _opciones.Vision.TimeoutSegundos * 2);

        // La validacion de entrada va FUERA del semaforo: rechazar un archivo de 50 MB
        // no debe esperar a que se libere un hueco de OCR.
        var bytes = await _validador.ValidarYLeerAsync(pdf, _opciones.Entrada, ct).ConfigureAwait(false);

        await _limiteConcurrencia.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            // El presupuesto arranca al conseguir turno, no al entrar al metodo. El
            // semaforo es de toda la aplicacion, no de cada usuario, asi que el tiempo
            // en su cola depende de cuanta gente este subiendo a la vez: contandolo,
            // bastaba un lote grande para que las constancias del final agotaran los
            // segundos esperando y fallaran sin haberse llegado a procesar.
            //
            // Ademas la espera se hace ahora con el token de la peticion. Antes se hacia
            // con el enlazado, y una espera larga cancelaba el WaitAsync de arriba, fuera
            // de este catch: la excepcion salia cruda y el usuario leia "The operation
            // was canceled" en lugar del mensaje de timeout.
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(segundos));
            using var enlazado = CancellationTokenSource.CreateLinkedTokenSource(ct, timeout.Token);

            try
            {
                return await ProcesarAsync(bytes, cronometro, enlazado.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (timeout.IsCancellationRequested && !ct.IsCancellationRequested)
            {
                throw new TimeoutException(
                    $"El analisis supero el limite de {segundos} segundos.");
            }
        }
        finally
        {
            _limiteConcurrencia.Release();
        }
    }

    public Task<IReadOnlyList<Verificacion>> RevalidarAsync(CamposCurp campos, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(VerificadorCruzado.Ejecutar(campos, _opciones.Umbrales));
    }

    // ---------------------------------------------------------------------------------
    private async Task<CurpLecturaResultado> ProcesarAsync(byte[] bytes, Stopwatch cronometro, CancellationToken ct)
    {
        var advertencias = new List<string>();
        var campos = new CamposCurp();
        string? textoFuente = null;

        // Se guardan aparte los textos de cada ruta para poder decir de cual salio cada
        // frase detectada. Con el texto ya mezclado no se podria distinguir.
        string? textoNativo = null;
        string? textoOcr = null;

        // --- Rasterizado (una sola vez, se reutiliza para QR, OCR e imagen del frontend)
        ImagenPagina? pagina1 = null;
        try
        {
            using var ms = new MemoryStream(bytes, writable: false);
            var paginas = await _rasterizador
                .RasterizarAsync(ms, _opciones.Ocr.Dpi, _opciones.Entrada.PaginasMaximas, ct)
                .ConfigureAwait(false);

            pagina1 = paginas.FirstOrDefault();
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            advertencias.Add("No se pudo rasterizar el PDF: " + ex.Message);
        }

        // --- Ruta 1: codigo QR ---------------------------------------------------------
        // Se le pasa la imagen SIN binarizar: ZXing binariza mejor por su cuenta, y sobre
        // un QR el Otsu global destruye mas de lo que ayuda.
        if (pagina1 is not null) IntentarQr(campos, pagina1, ct);

        // Reintento a otras resoluciones.
        //
        // Medido sobre un escaneo real de baja resolucion: el QR se decodificaba a 150,
        // 200 y 600 DPI, pero NO a 300, que es el valor por defecto. Al reescalar una
        // imagen de baja resolucion a 300 DPI la interpolacion emborrona los modulos del
        // codigo; a 150 no hay reescalado porque coincide con el nativo, y a 600 el
        // factor es limpio. Un solo DPI fijo era una suposicion equivocada.
        if (!campos.Curp.TieneValor)
        {
            foreach (var dpi in _opciones.Ocr.DpiAlternativosQr)
            {
                if (dpi == _opciones.Ocr.Dpi) continue;
                ct.ThrowIfCancellationRequested();

                try
                {
                    using var ms = new MemoryStream(bytes, writable: false);
                    var otras = await _rasterizador.RasterizarAsync(ms, dpi, 1, ct).ConfigureAwait(false);
                    if (otras.Count == 0) continue;

                    IntentarQr(campos, otras[0], ct);
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    advertencias.Add($"No se pudo rasterizar a {dpi} DPI para el QR: {ex.Message}");
                    continue;
                }

                if (!campos.Curp.TieneValor) continue;

                advertencias.Add(
                    $"El codigo QR solo se pudo decodificar a {dpi} DPI, no a los {_opciones.Ocr.Dpi} " +
                    "por defecto. Suele indicar un escaneo de baja resolucion.");
                break;
            }
        }

        if (!campos.Curp.TieneValor)
        {
            advertencias.Add("No se encontro ninguna CURP con digito verificador correcto en los codigos QR.");
        }

        // --- Ruta 2: capa de texto nativa ----------------------------------------------
        // Se intenta siempre, aunque el QR ya haya resuelto la CURP: los otros 8 campos
        // salen de aqui y cuesta milisegundos.
        try
        {
            using var ms = new MemoryStream(bytes, writable: false);
            textoNativo = await _textoNativo.ExtraerAsync(ms, ct).ConfigureAwait(false);
            textoFuente = textoNativo;
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            advertencias.Add("No se pudo leer la capa de texto: " + ex.Message);
        }

        if (!string.IsNullOrWhiteSpace(textoFuente))
        {
            var deTexto = _extractor.Extraer(textoFuente, OrigenDato.TextoNativo, ConfianzaTextoNativo);
            Corroborar(campos, deTexto, advertencias);
            Fusionar(campos, deTexto);
        }
        else
        {
            advertencias.Add("El PDF no trae capa de texto aprovechable.");
        }

        // --- Ruta 3: OCR ----------------------------------------------------------------
        var faltanCampos = !campos.Curp.TieneValor
                           || !CurpDigitoVerificador.EsCorrecto(campos.Curp.Valor)
                           || FaltanCamposImpresos(campos);

        // Con el QR como fuente primaria los nueve campos pueden estar completos sin haber
        // leido una sola letra del documento impreso, y entonces "faltanCampos" es falso.
        // Eso NO basta para saltarse el OCR: hay dos cosas que no salen de rellenar campos.
        //
        //   - La leyenda "CURP Certificada: verificada con el Registro Civil" esta impresa
        //     y NO viaja en el QR. Sin leer el documento no se detecta nunca.
        //   - Sin texto impreso no hay contra que corroborar lo que dijo el QR, y el
        //     documento acabaria comprobandose solo contra si mismo.
        //
        // Por eso el OCR corre tambien cuando el PDF no trajo capa de texto, aunque no
        // falte ningun campo.
        var sinTextoImpreso = string.IsNullOrWhiteSpace(textoFuente);

        if ((faltanCampos || sinTextoImpreso) && pagina1 is not null)
        {
            var preparada = _preprocesador.Preparar(pagina1, new OpcionesPreproceso(
                _opciones.Ocr.CorregirInclinacion,
                _opciones.Ocr.InclinacionMaximaGrados,
                _opciones.Ocr.Binarizar,
                _opciones.Ocr.RecorteSuperior,
                _opciones.Ocr.RecorteInferior));

            // Pasada general, para los campos impresos.
            var general = await _ocr
                .ReconocerAsync(preparada, new OcrPeticion(_opciones.Ocr.Idioma), ct)
                .ConfigureAwait(false);

            var confianzaOcr = Math.Clamp(general.ConfianzaMedia, 0.0, 0.95);
            textoOcr = general.Texto;
            textoFuente = string.IsNullOrWhiteSpace(textoFuente)
                ? general.Texto
                : textoFuente + "\n" + general.Texto;

            var deOcr = _extractor.Extraer(general.Texto, OrigenDato.Ocr, confianzaOcr);
            Corroborar(campos, deOcr, advertencias);
            Fusionar(campos, deOcr);

            // Pasada acotada a A-Z0-9, solo si aun no hay una CURP con checksum correcto.
            //
            // La idea es reducir las confusiones tipicas (O/0, I/1, S/5), pero medido no
            // funciona asi: acotar el conjunto BAJA la confianza de forma consistente
            // (0.94 -> 0.26 en un documento limpio, 0.79 -> 0.14 en un escaneo malo). Con
            // el motor LSTM la lista blanca estorba.
            //
            // Se conserva porque es estrictamente aditiva: solo corre cuando la pasada
            // general no dio nada valido, y nunca pisa un resultado bueno. En ese punto la
            // alternativa es devolver nada. Vaciar ListaBlancaCurp la desactiva.
            if (!string.IsNullOrEmpty(_opciones.Ocr.ListaBlancaCurp) &&
                !CurpDigitoVerificador.EsCorrecto(campos.Curp.Valor))
            {
                var acotada = await _ocr
                    .ReconocerAsync(preparada, new OcrPeticion(_opciones.Ocr.Idioma, _opciones.Ocr.ListaBlancaCurp), ct)
                    .ConfigureAwait(false);

                var candidatas = CurpEstructura.Buscar(acotada.Texto);
                var mejor = candidatas.FirstOrDefault(CurpDigitoVerificador.EsCorrecto) ?? candidatas.FirstOrDefault();

                if (mejor is not null && (!campos.Curp.TieneValor || CurpDigitoVerificador.EsCorrecto(mejor)))
                {
                    var conf = Math.Clamp(acotada.ConfianzaMedia, 0.0, 0.95);
                    if (!CurpDigitoVerificador.EsCorrecto(mejor)) conf *= 0.7;
                    campos.Curp = CampoExtraido.De(mejor, conf, OrigenDato.Ocr, acotada.Texto.Trim());
                }
            }
        }

        // --- Correccion asistida por checksum -------------------------------------------
        CorreccionChecksum? correccion = null;

        if (campos.Curp.TieneValor && !CurpDigitoVerificador.EsCorrecto(campos.Curp.Valor))
        {
            correccion = CurpCorrector.Intentar(
                CurpEstructura.Normalizar(campos.Curp.Valor),
                _opciones.Correccion,
                _opciones.Umbrales.EdadMaximaAnios);

            if (correccion.CorregidoAutomaticamente)
            {
                var corregida = correccion.Candidatos[0];
                advertencias.Add(
                    $"CURP corregida automaticamente por checksum: {campos.Curp.Valor} -> {corregida}.");

                campos.Curp = new CampoExtraido
                {
                    Valor = corregida,
                    Confianza = _opciones.Umbrales.ConfianzaTrasCorreccion,
                    Origen = campos.Curp.Origen,
                    TextoCrudo = campos.Curp.TextoCrudo ?? campos.Curp.Valor,
                };
            }
        }

        // --- Frases marcadoras -------------------------------------------------------------
        // Se busca primero en la capa de texto, que es fiable, y solo despues en el OCR.
        // Asi cada frase detectada sabe de que ruta salio, que es justo lo que hace falta
        // para saber cuanto fiarse de ella: una marca de certificacion leida del texto
        // nativo es un hecho; leida del OCR de un escaneo malo, un indicio.
        var frases = _detectorFrases.Detectar(
            textoNativo, _opciones.Frases.Buscar, _opciones.Frases.SimilitudMinima, OrigenDato.TextoNativo);

        if (!string.IsNullOrWhiteSpace(textoOcr) && frases.Any(f => !f.Detectada))
        {
            var enOcr = _detectorFrases.Detectar(
                textoOcr, _opciones.Frases.Buscar, _opciones.Frases.SimilitudMinima, OrigenDato.Ocr);

            // Solo se sustituyen las que no se habian detectado ya en el texto nativo.
            frases = frases
                .Select(f => f.Detectada ? f : enOcr.FirstOrDefault(o => o.Clave == f.Clave) ?? f)
                .ToList();
        }

        // --- Ruta 4, parte 1: lectura de vision y fusion selectiva --------------------------
        //
        // Va AQUI y no mas abajo por una razon de orden: lo que se fusione tiene que pasar
        // por las 9 verificaciones igual que cualquier otro campo. Un campo que entra sin
        // verificarse seria peor que no tenerlo.
        //
        // Se guarda copia de la lectura local ANTES de fusionar. Sin ella, la comparacion
        // de mas abajo se haria contra unos campos que ya incluyen lo aportado por la
        // vision, todo saldria "Coincide" y la medida que justifica la ruta se destruiria
        // a si misma.
        //
        // El try/catch deja el resultado local intacto ante cualquier fallo. Ojo: con la
        // fusion activada la ruta 4 SI puede cambiar el estado. Lo que se conserva es la
        // otra mitad de la garantia: si la ruta falla, no esta o no tiene credenciales, el
        // resultado es identico al de las rutas 1-3 solas.
        LecturaVision? lecturaVision = null;
        CamposCurp? localSinFusionar = null;
        IReadOnlyList<CampoFusionado> fusiones = Array.Empty<CampoFusionado>();

        if (_vision is not null)
        {
            try
            {
                lecturaVision = await _vision.LeerAsync(bytes, ct).ConfigureAwait(false);

                localSinFusionar = campos.Copia();
                fusiones = FusionadorVision.Fusionar(
                    campos, lecturaVision, _opciones.Vision, _opciones.Umbrales.EdadMaximaAnios);

                if (fusiones.Count > 0)
                {
                    advertencias.Add(
                        $"{fusiones.Count} campo(s) se completaron con la ruta 4 (vision): " +
                        string.Join(", ", fusiones.Select(f => f.Campo)) +
                        ". Llevan OrigenDato.Vision; el detalle y el motivo estan en Fusiones.");
                }
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                advertencias.Add(
                    "La ruta de vision no se pudo completar y se ignoro; la lectura local no se ve " +
                    $"afectada. Motivo: {ex.GetType().Name}: {ex.Message}");
            }
        }

        // --- Separacion del nombre --------------------------------------------------------
        // Hay constancias que rotulan "Nombre" y ponen debajo la linea entera, sin separar
        // los apellidos. Se parte usando las cuatro iniciales de la CURP, y SOLO si hay
        // exactamente una particion compatible. Ver SeparadorNombre.
        SepararNombreSiHaceFalta(campos, advertencias);

        // --- Verificaciones --------------------------------------------------------------
        var verificaciones = VerificadorCruzado.Ejecutar(campos, _opciones.Umbrales).ToList();

        // Punto de extension: si alguien registro un IVerificadorExterno, sus resultados
        // se concatenan aqui. Sin implementaciones registradas esto no hace nada.
        foreach (var externo in _verificadoresExternos)
        {
            ct.ThrowIfCancellationRequested();
            verificaciones.AddRange(await externo.VerificarAsync(campos, ct).ConfigureAwait(false));
        }

        var confianzaGlobal = ClasificadorEstado.CalcularConfianzaGlobal(campos, verificaciones, _opciones.Umbrales);
        var estado = ClasificadorEstado.Clasificar(
            verificaciones, confianzaGlobal, correccion, _opciones.Umbrales, advertencias);

        // --- Ruta 4, parte 2: comparacion y arbitraje ---------------------------------------
        // Esta mitad va la ultima porque el arbitro necesita el estado ya calculado para
        // decidir si vale la pena pagar su llamada.
        //
        // La comparacion se hace contra la copia SIN fusionar, que es la que representa lo
        // que las rutas locales leyeron por su cuenta.
        //
        // Con su propio try: en el lote medido, dos arbitrajes murieron por timeout, y un
        // fallo del arbitro no debe poner en duda una lectura y una fusion que ya salieron
        // bien.
        IReadOnlyList<ComparacionCampo> comparacion = Array.Empty<ComparacionCampo>();
        VeredictoArbitro? arbitraje = null;

        if (_vision is not null && lecturaVision is not null)
        {
            comparacion = ComparadorVision.Comparar(localSinFusionar ?? campos, lecturaVision);

            var hayDudas = ComparadorVision.DebeArbitrar(comparacion, estado);
            if (hayDudas || !_opciones.Vision.ArbitrarSoloSiHayDudas)
            {
                try
                {
                    arbitraje = await _vision
                        .ArbitrarAsync(bytes, lecturaVision, comparacion, verificaciones, ct)
                        .ConfigureAwait(false);
                }
                catch (Exception ex) when (!ct.IsCancellationRequested)
                {
                    advertencias.Add(
                        "El arbitraje de la ruta 4 no se pudo completar y se ignoro; la lectura no se " +
                        $"ve afectada. Motivo: {ex.GetType().Name}: {ex.Message}");
                }
            }
        }

        // --- Imagen para el visor del frontend --------------------------------------------
        string? imagenBase64 = null;
        if (_opciones.Salida.IncluirImagenPagina && pagina1 is not null)
        {
            var jpeg = _rasterizador.AJpeg(pagina1, _opciones.Salida.AnchoMaximoImagen, _opciones.Salida.CalidadJpeg);
            if (jpeg.Length > 0) imagenBase64 = Convert.ToBase64String(jpeg);
        }

        cronometro.Stop();

        return new CurpLecturaResultado
        {
            Estado = estado,
            ConfianzaGlobal = confianzaGlobal,
            Campos = campos,
            Verificaciones = verificaciones,
            Frases = frases,
            Correccion = correccion,
            Desglose = CurpEstructura.Desglosar(CurpEstructura.Normalizar(campos.Curp.Valor)),
            ImagenPagina1Base64 = imagenBase64,
            Advertencias = advertencias,
            Duracion = cronometro.Elapsed,
            TextoFuente = _opciones.Salida.IncluirTextoFuente ? textoFuente : null,
            Vision = lecturaVision,
            Comparacion = comparacion,
            Arbitraje = arbitraje,
            Fusiones = fusiones,
        };
    }

    /// <summary>
    /// Extrae del QR todo lo que trae, no solo la CURP.
    ///
    /// El QR de RENAPO lleva DIEZ campos separados por barras, con los apellidos y los
    /// nombres ya separados. Ver <see cref="CamposDesdeQr"/> para el detalle y para por
    /// que importa. Antes solo se sacaba la CURP y el nombre se reconstruia del texto
    /// impreso, lo que dejaba en RequiereRevision a toda persona con apellido o nombre
    /// compuesto aunque el QR se hubiera leido perfectamente.
    ///
    /// Se conserva la busqueda por patron como respaldo: hay constancias cuyo QR no sigue
    /// este formato, y de esas se sigue rescatando al menos la CURP.
    ///
    /// Una pagina puede llevar mas de un QR —el de datos y el de la URL de verificacion—,
    /// asi que se recorren todos y gana el primero que traiga campos.
    /// </summary>
    private void IntentarQr(CamposCurp campos, ImagenPagina imagen, CancellationToken ct)
    {
        CampoExtraido? soloCurp = null;

        foreach (var (payload, _, _) in _lectorQr.Decodificar(imagen, ct))
        {
            if (CamposDesdeQr.TryLeer(payload, ConfianzaQr, out var delQr))
            {
                Fusionar(campos, delQr);
                return;
            }

            if (soloCurp is not null) continue;

            var candidata = CurpEstructura.Buscar(payload).FirstOrDefault(CurpDigitoVerificador.EsCorrecto);
            if (candidata is not null)
            {
                soloCurp = CampoExtraido.De(candidata, ConfianzaQr, OrigenDato.Qr, payload);
            }
        }

        // Ningun QR tenia el formato de campos: nos quedamos con lo que se pudo rescatar.
        if (soloCurp is not null) campos.Curp = soloCurp;
    }

    /// <summary>
    /// Vuelca en <paramref name="destino"/> los campos de <paramref name="nuevo"/> que
    /// mejoren lo que ya habia. Nunca pisa un valor con otro de menor confianza: asi el
    /// OCR no degrada lo que ya dio bien el QR o la capa de texto.
    /// </summary>
    private static void Fusionar(CamposCurp destino, CamposCurp nuevo)
    {
        // La CURP tiene regla propia: una con checksum correcto gana siempre a una sin el,
        // aunque venga de una ruta con menos confianza nominal.
        if (nuevo.Curp.TieneValor)
        {
            var actualOk = CurpDigitoVerificador.EsCorrecto(destino.Curp.Valor);
            var nuevaOk = CurpDigitoVerificador.EsCorrecto(nuevo.Curp.Valor);

            if ((nuevaOk && !actualOk) || (nuevaOk == actualOk && nuevo.Curp.Confianza > destino.Curp.Confianza))
            {
                destino.Curp = nuevo.Curp;
            }
        }

        destino.Nombres = Mejor(destino.Nombres, nuevo.Nombres);
        destino.ApellidoPaterno = Mejor(destino.ApellidoPaterno, nuevo.ApellidoPaterno);
        destino.ApellidoMaterno = Mejor(destino.ApellidoMaterno, nuevo.ApellidoMaterno);
        destino.FechaNacimiento = Mejor(destino.FechaNacimiento, nuevo.FechaNacimiento);
        destino.Sexo = Mejor(destino.Sexo, nuevo.Sexo);
        destino.EntidadNacimiento = Mejor(destino.EntidadNacimiento, nuevo.EntidadNacimiento);
        destino.Folio = Mejor(destino.Folio, nuevo.Folio);
        destino.FechaEmision = Mejor(destino.FechaEmision, nuevo.FechaEmision);
    }

    /// <summary>
    /// Corroboracion: avisa de los campos donde lo impreso en el documento dice algo
    /// distinto de lo que traia el QR.
    ///
    /// Con el QR como fuente primaria, <see cref="Mejor"/> descarta el valor impreso por
    /// tener menos confianza. Eso es lo correcto —el QR es lectura de maquina y el texto
    /// pasa por OCR—, pero descartarlo EN SILENCIO tira la unica comprobacion realmente
    /// independiente que tiene el modulo: las verificaciones cruzadas contrastan la CURP
    /// contra campos que ahora salen del mismo QR, asi que sin esto el documento se estaria
    /// comprobando contra si mismo.
    ///
    /// No cambia ningun valor ni ningun estado: solo deja constancia para quien revise.
    /// Una discrepancia aqui casi siempre es un fallo de OCR, pero es tambien la unica
    /// senal que delataria un QR que no corresponde al documento en el que esta impreso.
    /// </summary>
    private static void Corroborar(CamposCurp delQr, CamposCurp impreso, List<string> advertencias)
    {
        Comparar("nombres", delQr.Nombres, impreso.Nombres);
        Comparar("primer apellido", delQr.ApellidoPaterno, impreso.ApellidoPaterno);
        Comparar("segundo apellido", delQr.ApellidoMaterno, impreso.ApellidoMaterno);
        Comparar("fecha de nacimiento", delQr.FechaNacimiento, impreso.FechaNacimiento);
        Comparar("sexo", delQr.Sexo, impreso.Sexo);
        Comparar("entidad de nacimiento", delQr.EntidadNacimiento, impreso.EntidadNacimiento);

        void Comparar(string etiqueta, CampoExtraido qr, CampoExtraido texto)
        {
            if (qr.Origen != OrigenDato.Qr || !qr.TieneValor || !texto.TieneValor) return;
            if (string.Equals(qr.Valor, texto.Valor, StringComparison.OrdinalIgnoreCase)) return;

            // Hay constancias que imprimen el nombre entero en una linea, asi que el
            // extractor mete "FLOR DE LIS LOPEZ JIMENEZ" en Nombres mientras el QR trae
            // solo "FLOR DE LIS". Eso no es una discrepancia, es la misma lectura con
            // distinto recorte: si uno contiene al otro, se callan.
            if (texto.Valor!.Contains(qr.Valor!, StringComparison.OrdinalIgnoreCase) ||
                qr.Valor!.Contains(texto.Valor!, StringComparison.OrdinalIgnoreCase)) return;

            advertencias.Add(
                $"El {etiqueta} impreso en el documento (\"{texto.Valor}\") no coincide con el del " +
                $"codigo QR (\"{qr.Valor}\"). Se conserva el del QR. Suele ser un fallo de OCR, " +
                "pero conviene mirarlo.");
        }
    }

    private static CampoExtraido Mejor(CampoExtraido actual, CampoExtraido candidato)
    {
        if (!candidato.TieneValor) return actual;
        if (!actual.TieneValor) return candidato;
        return candidato.Confianza > actual.Confianza ? candidato : actual;
    }

    /// <summary>
    /// Solo se llama al OCR si falta algo que el OCR pueda aportar. Un PDF con capa de
    /// texto completa se resuelve sin rasterizar nada mas, que es el caso barato.
    /// </summary>
    /// <summary>
    /// Reparte el nombre completo en nombres y apellidos cuando el documento no los trae
    /// separados. No toca nada si ya vienen separados, si el reparto no es unico, o si la
    /// opcion esta desactivada.
    ///
    /// La confianza NO se hereda tal cual: el reparto es una deduccion, no una lectura, y
    /// se marca con su propia confianza para que el revisor sepa distinguirlas.
    /// </summary>
    private void SepararNombreSiHaceFalta(CamposCurp campos, List<string> advertencias)
    {
        if (!_opciones.Umbrales.SepararNombreCompleto) return;

        // Si ya hay apellidos separados, el documento los traia y no hay nada que deducir.
        if (campos.ApellidoPaterno.TieneValor || !campos.Nombres.TieneValor) return;

        var partido = SeparadorNombre.Separar(campos.Nombres.Valor, campos.Curp.Valor);
        if (partido is null)
        {
            advertencias.Add(
                "El nombre venia en una sola linea y no se pudo repartir en nombres y apellidos: " +
                "ninguna division cuadra con las iniciales de la CURP, o hay mas de una posible.");
            return;
        }

        var confianza = _opciones.Umbrales.ConfianzaNombreSeparado;
        const OrigenDato origen = OrigenDato.DeducidoDeCurp;
        var crudo = campos.Nombres.Valor;

        campos.Nombres = CampoExtraido.De(partido.Nombres, confianza, origen, crudo);
        campos.ApellidoPaterno = CampoExtraido.De(partido.Paterno, confianza, origen, crudo);

        if (!string.IsNullOrWhiteSpace(partido.Materno))
        {
            campos.ApellidoMaterno = CampoExtraido.De(partido.Materno, confianza, origen, crudo);
        }
    }

    private static bool FaltanCamposImpresos(CamposCurp campos)
        => !campos.FechaNacimiento.TieneValor
           || !campos.Sexo.TieneValor
           || !campos.EntidadNacimiento.TieneValor
           || !campos.Nombres.TieneValor
           || !campos.ApellidoPaterno.TieneValor;
}
