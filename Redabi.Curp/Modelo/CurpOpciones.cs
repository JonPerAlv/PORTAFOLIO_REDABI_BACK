namespace Redabi.Curp.Modelo;

/// <summary>
/// Toda la parametrizacion del modulo. Ningun umbral vive como constante en el codigo:
/// estan aqui para poder recalibrarlos con datos reales sin recompilar.
/// Se enlaza desde la seccion "Curp" de appsettings.json.
/// </summary>
public sealed class CurpOpciones
{
    public const string SeccionConfiguracion = "Curp";

    public UmbralesOpciones Umbrales { get; set; } = new();
    public EntradaOpciones Entrada { get; set; } = new();
    public OcrOpciones Ocr { get; set; } = new();
    public CorreccionOpciones Correccion { get; set; } = new();
    public FrasesOpciones Frases { get; set; } = new();
    public SalidaOpciones Salida { get; set; } = new();
    public VisionOpciones Vision { get; set; } = new();
}

/// <summary>Una frase que se busca en el documento.</summary>
public sealed class FraseBuscada
{
    /// <summary>Identificador corto y estable. El frontend lo usa para saber que mostrar.</summary>
    public string Clave { get; set; } = string.Empty;

    public string Texto { get; set; } = string.Empty;

    /// <summary>Que significa que aparezca. Se muestra al revisor.</summary>
    public string? Descripcion { get; set; }
}

public sealed class FrasesOpciones
{
    /// <summary>
    /// Fraccion minima de las palabras significativas de la frase que hay que encontrar
    /// para darla por detectada.
    ///
    /// 0.80 deja margen para que el OCR se coma una palabra de cinco sin perder la
    /// deteccion, y sigue siendo exigente: con dos de cinco no se da por buena. Subirlo
    /// a 1.0 obliga a que aparezcan todas, lo que sobre un escaneo malo casi nunca pasa.
    /// </summary>
    public double SimilitudMinima { get; set; } = 0.80;

    /// <summary>
    /// Frases a buscar. Se devuelven TODAS en el resultado, detectadas o no: que una
    /// constancia NO diga "CURP Certificada" es informacion, no ausencia de informacion.
    /// </summary>
    public FraseBuscada[] Buscar { get; set; } =
    {
        new()
        {
            Clave = "CurpCertificada",
            Texto = "CURP Certificada: verificada con el Registro Civil",
            Descripcion = "RENAPO ha contrastado la CURP contra el acta del Registro Civil. " +
                          "Es una garantia superior a la del digito verificador, que solo comprueba " +
                          "que la clave esta bien formada.",
        },
    };
}

public sealed class UmbralesOpciones
{
    /// <summary>Confianza global minima para clasificar como Valido (ademas de que pase todo).</summary>
    public double ConfianzaMinimaValido { get; set; } = 0.90;

    /// <summary>Por debajo de esto no hay nada aprovechable; se clasifica RequiereRevision.</summary>
    public double ConfianzaMinimaRevision { get; set; } = 0.60;

    /// <summary>Confianza que se asigna a una CURP corregida automaticamente por checksum.</summary>
    public double ConfianzaTrasCorreccion { get; set; } = 0.85;

    /// <summary>Umbral de la banda "alta" que muestra el frontend.</summary>
    public double ConfianzaCampoAlta { get; set; } = 0.90;

    /// <summary>Umbral de la banda "media" que muestra el frontend.</summary>
    public double ConfianzaCampoMedia { get; set; } = 0.60;

    /// <summary>Edad maxima admitida en la verificacion 7 (fecha razonable).</summary>
    public int EdadMaximaAnios { get; set; } = 120;

    /// <summary>
    /// Cuantas de las 4 verificaciones cruzadas (fecha, sexo, entidad, homoclave/siglo)
    /// tienen que pasar de verdad para poder clasificar como Valido. Con 0, una lectura
    /// de QR impecable pero sin ningun campo impreso legible se daria por buena sin que
    /// nadie haya corroborado nada.
    ///
    /// El valor es 2 y no 1 por lo que se vio en un escaneo real de baja resolucion: solo
    /// se leyeron 2 de los 8 campos impresos, y la unica cruzada que pasaba era la de
    /// entidad. Esa es corroboracion debil: la clave MC ("Mexico") es la mas frecuente y
    /// la palabra MEXICO aparece por todo el documento (nacionalidad, encabezados), asi
    /// que puede coincidir por casualidad y no por haber leido bien el campo.
    ///
    /// Exigir dos cruzadas manda esos casos a RequiereRevision, que es la respuesta
    /// honesta para un documento del que apenas se pudo leer nada. Bajarlo a 1 acepta mas
    /// documentos automaticamente a cambio de mas falsos "Valido".
    /// </summary>
    public int MinimoVerificacionesCruzadasParaValido { get; set; } = 0;

    /// <summary>
    /// Repartir el nombre completo en nombres y apellidos cuando el documento lo imprime
    /// en una sola linea, usando las cuatro iniciales de la CURP como guia.
    ///
    /// Activado porque sin esto un formato de constancia bastante comun sale con 3 campos
    /// de 9 y no puede llegar a Valido nunca. Se puede apagar: el reparto es una deduccion
    /// a partir de la clave, no una lectura del documento, y quien audite puede preferir
    /// no tener campos deducidos mezclados con campos leidos.
    /// </summary>
    public bool SepararNombreCompleto { get; set; } = true;

    /// <summary>
    /// Confianza de los campos que salen del reparto del nombre. Deliberadamente por
    /// debajo de la de un campo leido: el reparto se deduce de la CURP, y si la CURP
    /// estuviera mal el reparto lo estaria tambien.
    /// </summary>
    public double ConfianzaNombreSeparado { get; set; } = 0.85;

    /// <summary>
    /// Cuanto sube la confianza global por cada verificacion cruzada que pasa. Es el
    /// valor de la corroboracion independiente: los mismos datos leidos dos veces por
    /// vias distintas. Acotado a 1.0.
    /// </summary>
    public double BonoPorVerificacionCruzada { get; set; } = 0.05;
}

public sealed class EntradaOpciones
{
    public long TamanoMaximoBytes { get; set; } = 10 * 1024 * 1024;
    public int PaginasMaximas { get; set; } = 3;
    public int TimeoutSegundos { get; set; } = 45;

    /// <summary>Tesseract es intensivo en CPU; sin tope, unas pocas subidas simultaneas tumban el proceso.</summary>
    public int ConcurrenciaMaxima { get; set; } = 2;
}

public sealed class OcrOpciones
{
    /// <summary>Carpeta con spa.traineddata y osd.traineddata. No se versionan en el repo.</summary>
    public string RutaTessdata { get; set; } = "./tessdata";

    public string Idioma { get; set; } = "spa";

    /// <summary>
    /// Resolucion de rasterizado para el OCR.
    ///
    /// 400 y no los 300 habituales. Los 300 DPI son suficientes para los datos, que van en
    /// cuerpo grande, pero NO para las marcas del pie, que van en letra mucho mas pequena:
    /// medido sobre un escaneo real, la frase de certificacion pasa de no detectarse (0.40)
    /// a detectarse (0.80) solo por subir de 300 a 400, con el mismo numero de campos
    /// extraidos y un 27 % mas de tiempo.
    ///
    /// Mas no es mejor: en ese mismo documento 600 DPI empeora la frase a 0.20. Reescalar
    /// un original de poca resolucion acaba inventando bordes. Por eso esto es un valor
    /// calibrado y no una constante: si un lote de documentos se comporta distinto, se
    /// mide con el comando <c>diagnostico</c> y se cambia aqui.
    /// </summary>
    public int Dpi { get; set; } = 400;

    /// <summary>
    /// Resoluciones a las que se reintenta el QR si a <see cref="Dpi"/> no se decodifica.
    ///
    /// No es exceso de celo. Medido sobre un escaneo real de baja resolucion: el QR se
    /// decodificaba a 150, 200 y 600 DPI, pero no a 300 ni a 400, y entonces 300 era el
    /// unico valor que se probaba. Al reescalar una imagen de poca resolucion la
    /// interpolacion emborrona los modulos del codigo; a 150 no hay reescalado cuando
    /// coincide con el nativo, y a 600 el factor de escala es limpio.
    ///
    /// Se prueban en orden y se para en la primera que funcione, asi que conviene dejar
    /// las mas baratas primero: cada reintento cuesta un rasterizado.
    /// </summary>
    public int[] DpiAlternativosQr { get; set; } = { 150, 600 };

    /// <summary>
    /// Conjunto al que se acota el OCR en la segunda pasada, la que busca especificamente
    /// la CURP. Dejarlo vacio desactiva esa pasada.
    ///
    /// Medido: acotar el conjunto BAJA la confianza de forma consistente (0.94 -> 0.26 en
    /// un documento limpio, 0.79 -> 0.14 en un escaneo de baja resolucion). Con el motor
    /// LSTM de Tesseract 4/5 la lista blanca es contraproducente, no una ayuda.
    ///
    /// Se mantiene activa porque la segunda pasada SOLO se ejecuta cuando la general no
    /// encontro ninguna CURP con checksum correcto, y nunca puede pisar un resultado
    /// bueno: en ese punto la alternativa es no devolver nada.
    /// </summary>
    public string ListaBlancaCurp { get; set; } = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>
    /// Zona vertical de la pagina que se manda al OCR, en fracciones de la altura.
    /// Con 0.0 y 1.0 se procesa la pagina entera, que es el valor por defecto.
    ///
    /// La idea de recortar es quitar el pie legal y quedarse con la zona de datos. Antes
    /// de activarlo, medir con el comando diagnostico: el recorte SIEMPRE sube la
    /// confianza media que reporta Tesseract, porque esa media se calcula sobre todas las
    /// palabras y la letra pequena del pie es la que peor se lee. Esa subida es un
    /// espejismo si no viene acompanada de mas campos extraidos.
    ///
    /// Riesgo real: el folio y la fecha de emision suelen ir en la mitad inferior. Un
    /// recorte agresivo los pierde.
    /// </summary>
    public double RecorteSuperior { get; set; } = 0.0;

    /// <inheritdoc cref="RecorteSuperior"/>
    public double RecorteInferior { get; set; } = 1.0;

    /// <summary>Corregir inclinacion antes del OCR.</summary>
    public bool CorregirInclinacion { get; set; } = true;

    /// <summary>Angulo maximo que se intenta corregir, en grados.</summary>
    public double InclinacionMaximaGrados { get; set; } = 8.0;

    /// <summary>
    /// Binarizacion por Otsu antes del OCR. **Desactivada por defecto, y es deliberado.**
    ///
    /// Es sabiduria heredada de Tesseract 3, cuando binarizar antes ayudaba. Con el motor
    /// LSTM de Tesseract 4/5 estorba: el motor hace su propio umbralizado adaptativo, y
    /// darle una imagen ya binarizada le quita la informacion de grises con la que
    /// trabajar.
    ///
    /// Medido sobre dos documentos: en uno limpio da exactamente igual (0.94 con y sin);
    /// en un escaneo real de baja resolucion es destructivo, 0.79 sin binarizar frente a
    /// 0.49 con Otsu, y con Otsu ademas se pierde la CURP entera.
    ///
    /// Se conserva la opcion porque un fax en blanco y negro puro o un documento con
    /// fondo muy sucio podrian beneficiarse. Antes de activarla, medir con el comando
    /// diagnostico sobre documentos reales.
    /// </summary>
    public bool Binarizar { get; set; } = false;
}

public sealed class CorreccionOpciones
{
    public bool Habilitada { get; set; } = true;

    /// <summary>
    /// Sin tope la enumeracion crece exponencialmente: una CURP con varios ceros y oes
    /// genera miles de variantes.
    /// </summary>
    public int MaximoSustituciones { get; set; } = 2;

    public int MaximoCandidatos { get; set; } = 512;
}

public sealed class SalidaOpciones
{
    public bool IncluirImagenPagina { get; set; } = true;
    public int CalidadJpeg { get; set; } = 70;
    public int AnchoMaximoImagen { get; set; } = 1200;

    /// <summary>Incluir el texto completo del que salieron los campos. Util para calibrar, ruidoso en produccion.</summary>
    public bool IncluirTextoFuente { get; set; } = false;

    /// <summary>Duracion esperada del analisis, en segundos. El frontend la usa para la barra por etapas.</summary>
    public int DuracionEstimadaSegundos { get; set; } = 12;
}

/// <summary>
/// Ruta 4: lectura por modelo de vision (Claude).
///
/// AVISO DE PRIVACIDAD: con esta ruta activa el PDF completo sale del equipo hacia la API
/// de Anthropic, y con el la CURP, el nombre completo y la fecha de nacimiento. El modulo
/// dejo de ser de procesado 100% local el dia que se anadio esto. Ver la seccion
/// correspondiente del README antes de desplegarlo sobre documentos reales.
/// </summary>
public sealed class VisionOpciones
{
    /// <summary>
    /// Apagarla devuelve el modulo a las tres rutas locales, sin ninguna llamada de red
    /// y sin ningun dato saliendo del equipo. El resultado de las rutas 1-3 es identico
    /// con la ruta encendida o apagada, porque esta no fusiona.
    /// </summary>
    public bool Habilitada { get; set; } = true;

    /// <summary>
    /// Agente 1, lector. Sonnet 5 y no Opus: esto es transcripcion de campos rotulados,
    /// no razonamiento, y medido en costo son 4 centavos de dolar de diferencia sobre 50
    /// documentos. El que necesita cabeza es el arbitro.
    /// </summary>
    public string ModeloLector { get; set; } = "claude-sonnet-5";

    /// <summary>Agente 2, arbitro.</summary>
    public string ModeloArbitro { get; set; } = "claude-sonnet-5";

    /// <summary>
    /// Esfuerzo del lector: "low", "medium", "high", "xhigh" o "max". Bajo a proposito.
    /// Leer nueve campos de una constancia no mejora por pensarlo mas, y el esfuerzo es
    /// lo que mas mueve el costo porque se paga en tokens de salida, cinco veces mas
    /// caros que los de entrada.
    /// </summary>
    public string EsfuerzoLector { get; set; } = "low";

    /// <summary>
    /// Esfuerzo del arbitro. Alto, y aqui si se paga a gusto: solo corre en los
    /// documentos que ya iban a costar una revision manual, y el razonamiento ES el
    /// producto. Un veredicto mal argumentado no ahorra nada al revisor.
    /// </summary>
    public string EsfuerzoArbitro { get; set; } = "high";

    /// <summary>
    /// Llamar al arbitro solo cuando hay algo que dirimir (discrepancia entre las dos
    /// lecturas, o estado local distinto de Valido). Ponerlo en false lo llama SIEMPRE:
    /// util para calibrar sobre un lote de prueba, caro en produccion.
    /// </summary>
    public bool ArbitrarSoloSiHayDudas { get; set; } = true;

    /// <summary>Tope de tokens de salida por llamada. El lector no necesita mas; el arbitro tampoco.</summary>
    public int MaxTokensLector { get; set; } = 4096;

    /// <inheritdoc cref="MaxTokensLector"/>
    public int MaxTokensArbitro { get; set; } = 8192;

    /// <summary>
    /// Timeout de cada llamada. Va por debajo de EntradaOpciones.TimeoutSegundos a
    /// proposito: si la API se atasca, lo correcto es devolver la lectura local a tiempo,
    /// no agotar el presupuesto entero del analisis esperando a la ruta que no decide.
    /// </summary>
    public int TimeoutSegundos { get; set; } = 30;

    /// <summary>
    /// Fusionar en la lectura local los campos que la vision aporta.
    ///
    /// En false la ruta 4 vuelve a ser de solo comparacion: se reporta al lado y no toca
    /// Estado ni Campos. Util para volver a medir sin cambiar el resultado.
    ///
    /// En true, y esto hay que tenerlo claro, un modelo de lenguaje pasa a influir en la
    /// clasificacion de un documento de identidad. La fusion es SELECTIVA justo por eso:
    /// solo entran campos que el modelo declara haber leido del papel, nunca deducidos, y
    /// nunca pisando un valor local salvo los dos casos que documenta FusionadorVision.
    /// </summary>
    public bool Fusionar { get; set; } = true;

    /// <summary>
    /// Confianza minima autodeclarada para que un campo pueda fusionarse.
    ///
    /// 0.70 y no mas alto porque el filtro que de verdad separa el grano es Impreso, no
    /// este numero: la confianza la declara el mismo modelo que puede estar equivocado, y
    /// en el lote medido dio 0.95 a una CURP de 17 caracteres. Sirve para descartar lo que
    /// el modelo mismo marca como dudoso, no para dar nada por bueno.
    /// </summary>
    public double ConfianzaMinimaParaFusionar { get; set; } = 0.70;

    /// <summary>
    /// Techo de confianza de un campo fusionado. Por debajo del QR (1.00) y de la capa de
    /// texto (0.95) a proposito: un 0.97 autodeclarado por un modelo no es comparable con
    /// una lectura exacta de PdfPig, y sin techo se ordenaria por delante de ella.
    /// </summary>
    public double ConfianzaMaxima { get; set; } = 0.90;

    /// <summary>
    /// Precio en dolares por millon de tokens de ENTRADA, para poder poner una cifra al
    /// lado del recuento de tokens del lote.
    ///
    /// Es configurable y no una constante porque es el unico numero de todo el modulo que
    /// caduca solo: las tarifas cambian y el codigo no se entera. El valor por defecto es
    /// el de Sonnet 5 en la API de primera parte a fecha de esta version. Antes de usar
    /// la cifra de costo para decidir nada, contrastarla con la pagina de precios: aqui
    /// solo es una estimacion, no una factura.
    /// </summary>
    public double PrecioEntradaPorMillon { get; set; } = 2.0;

    /// <inheritdoc cref="PrecioEntradaPorMillon"/>
    public double PrecioSalidaPorMillon { get; set; } = 10.0;

    /// <summary>Dolares que cuesta un uso concreto, con las tarifas configuradas arriba.</summary>
    public double Costo(UsoTokens? uso)
        => uso is null
            ? 0.0
            : uso.Entrada / 1_000_000.0 * PrecioEntradaPorMillon
              + uso.Salida / 1_000_000.0 * PrecioSalidaPorMillon;
}
