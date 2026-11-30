using Redabi.Curp.Contratos;

namespace Redabi.Curp.Modelo;

/// <summary>
/// Parametrizacion del lector de credencial INE. Se enlaza desde la seccion "Ine" de
/// appsettings.json.
///
/// Reutiliza <see cref="EntradaOpciones"/>, <see cref="SalidaOpciones"/> y
/// <see cref="CorreccionOpciones"/> del lector de CURP porque no tienen nada especifico de
/// aquel formato. La de OCR si es propia: la de CURP arrastra umbrales calibrados sobre
/// constancias en hoja completa y una lista blanca con nombre de CURP, que aqui solo
/// confundiria.
///
/// Ningun umbral vive como constante en el codigo. Los valores por defecto salen de UN
/// escaneo en buenas condiciones (escaner plano, 150 DPI, sin reflejos); los de campo van
/// a ser peores, asi que estan aqui para poder recalibrarlos sin recompilar.
/// </summary>
public sealed class IneOpciones
{
    public const string SeccionConfiguracion = "Ine";

    public UmbralesIneOpciones Umbrales { get; set; } = new();
    public EntradaOpciones Entrada { get; set; } = new();
    public OcrIneOpciones Ocr { get; set; } = new();
    public CorreccionOpciones Correccion { get; set; } = new();
    public SalidaOpciones Salida { get; set; } = new();
}

public sealed class UmbralesIneOpciones
{
    /// <summary>Confianza global minima para clasificar como Valido (ademas de que pase todo).</summary>
    public double ConfianzaMinimaValido { get; set; } = 0.90;

    /// <summary>Por debajo de esto no hay nada aprovechable; se clasifica RequiereRevision.</summary>
    public double ConfianzaMinimaRevision { get; set; } = 0.60;

    /// <summary>Umbral de la banda "alta" que muestra el frontend.</summary>
    public double ConfianzaCampoAlta { get; set; } = 0.90;

    /// <summary>Umbral de la banda "media" que muestra el frontend.</summary>
    public double ConfianzaCampoMedia { get; set; } = 0.60;

    /// <summary>
    /// Confianza que se asigna a un campo leido del QR.
    ///
    /// Es 1.0 y no menos porque un QR decodifica o no decodifica: lleva su propia
    /// correccion de errores Reed-Solomon, asi que una lectura que sale es una lectura
    /// exacta. No hay grados intermedios como en el OCR.
    /// </summary>
    public double ConfianzaQr { get; set; } = 1.00;

    /// <summary>
    /// Confianza de un campo leido de la MRZ cuando los cuatro digitos verificadores
    /// cuadran.
    ///
    /// Alta, pero por debajo del QR: los digitos verificadores de ICAO son modulo 10, asi
    /// que hay una entre diez de que una lectura corrupta cuadre por casualidad. Es una
    /// garantia muy fuerte, no una certeza.
    /// </summary>
    public double ConfianzaMrzValida { get; set; } = 0.95;

    /// <summary>
    /// Confianza de un campo de la MRZ cuando hubo que corregirlo contra su digito.
    /// Deliberadamente por debajo: la correccion es una deduccion, no una lectura.
    /// </summary>
    public double ConfianzaTrasCorreccion { get; set; } = 0.85;

    /// <summary>
    /// Confianza de un campo de la MRZ cuando su digito verificador NO cuadra.
    ///
    /// Se devuelve el valor igualmente en vez de descartarlo, porque a quien revisa a mano
    /// le sirve mas un nombre probablemente correcto que un hueco. Pero por debajo del
    /// umbral de revision, para que nunca pueda clasificar como Valido.
    /// </summary>
    public double ConfianzaMrzInvalida { get; set; } = 0.40;

    /// <summary>
    /// Confianza de una fecha de vencimiento DEDUCIDA de la fecha de emision del QR, cuando
    /// no se pudo leer la MRZ.
    ///
    /// Va por debajo de <see cref="ConfianzaMinimaRevision"/> a proposito: es una regla
    /// estadistica, no una lectura, y no debe poder empujar ningun documento a Valido.
    /// </summary>
    public double ConfianzaVencimientoEstimado { get; set; } = 0.50;
}

/// <summary>
/// Donde cae la MRZ respecto al QR de texto plano, en multiplos del LADO del QR.
///
/// POR QUE EN LADOS DE QR Y NO EN PIXELES NI EN MILIMETROS. El QR se imprime con un tamano
/// fijo en una posicion fija del reverso, asi que su lado es una regla graduada que viene
/// dentro de la propia imagen: sirve igual a 150 que a 600 DPI, y en una foto tomada de mas
/// lejos o mas cerca. Los milimetros obligarian a saber el DPI real del escaneo, que un PDF
/// no siempre dice.
///
/// LOS VALORES SALEN DE MEDIR, no de la especificacion del INE, que no es publica. Sobre 41
/// identificaciones reales, una sola pasada de OCR sobre esta banda saca la MRZ integra en
/// 17, incluidos 2 que el resto del proceso no consigue de ninguna forma. Son generosos a
/// proposito: cortar un solo caracter de una linea invalida el bloque entero, porque la MRZ
/// se busca como tres lineas de 30 caracteres.
///
/// A recalibrar si aparece un lote donde la banda falle sistematicamente; con Habilitada en
/// false se salta el intento y el proceso queda como antes de existir.
/// </summary>
public sealed class BandaMrzOpciones
{
    public bool Habilitada { get; set; } = true;

    /// <summary>Donde empieza la banda, contado hacia abajo desde el borde inferior del QR.</summary>
    public double ArribaEnLados { get; set; } = 1.1;

    /// <summary>Donde termina, misma referencia.</summary>
    public double AbajoEnLados { get; set; } = 2.9;

    /// <summary>Cuanto se extiende a la izquierda del QR. La MRZ cruza la tarjeta entera.</summary>
    public double IzquierdaEnLados { get; set; } = 6.2;

    /// <summary>Cuanto sobresale por la derecha del QR.</summary>
    public double DerechaEnLados { get; set; } = 0.8;
}

/// <summary>
/// OCR y rasterizado para el reverso del INE.
///
/// Es una clase propia y no <see cref="OcrOpciones"/> porque el problema es distinto: alli
/// se lee una constancia que ocupa la hoja entera; aqui una tarjeta que ocupa una fraccion
/// pequena de la pagina y cuya MRZ va en una fuente de unos 18 pixeles de alto a 150 DPI.
/// </summary>
public sealed class OcrIneOpciones
{
    /// <summary>
    /// Resoluciones de rasterizado para el OCR de la MRZ, en orden, parando en la primera
    /// que encuentre el bloque. Vacio usa <see cref="DpiOcrPorDefecto"/>.
    ///
    /// ES UNA ESCALERA Y NO UN VALOR PORQUE NO HAY UNO BUENO PARA TODOS. Medido sobre la
    /// misma tarjeta recortada, con el mismo preproceso:
    ///
    ///     lote real de campo   300 DPI -> "IDMEX2240206437&lt;&lt;0963123208511"  (exacta)
    ///                          600 DPI -> "AONEXP2AO2O6437&lt;&lt;096312320851:"  (corrompida)
    ///
    ///     hoja con las dos caras pegadas
    ///                          300 DPI -> no encuentra la MRZ
    ///                          600 DPI -> la lee entera
    ///
    /// Depende de la resolucion NATIVA del original: por debajo de ella se pierde detalle,
    /// y muy por encima se inventan bordes que el motor LSTM interpreta como trazos. Es el
    /// mismo efecto que ya documenta OcrOpciones.Dpi para las constancias de CURP, y la
    /// misma solucion que ya usa DpiQr para el codigo QR.
    ///
    /// 300 va primero porque acierta en la mayoria del lote real y cuesta la cuarta parte
    /// que 600 en pixeles. La segunda pasada solo se paga en los documentos que fallaron.
    /// </summary>
    public int[] DpiOcr { get; set; } = Array.Empty<int>();

    /// <summary>Resoluciones que se usan cuando <see cref="DpiOcr"/> no trae ninguna.</summary>
    public static readonly int[] DpiOcrPorDefecto = { 200 };

    /// <summary>
    /// Resoluciones a las que se intenta el QR, en orden, parando en la primera que
    /// decodifique. Vacio usa <see cref="DpiQrPorDefecto"/>.
    ///
    /// 150 va primero por una razon medida en el lector de CURP y que aqui se confirmo: el
    /// QR del reverso decodifica a la resolucion NATIVA del escaneo sin ningun reescalado,
    /// y reescalar una imagen de poca resolucion emborrona los modulos del codigo. Empezar
    /// por la mas barata, que ademas es la que mejor funciona.
    ///
    /// EMPIEZA VACIO Y NO CON LOS VALORES BUENOS, Y ES A PROPOSITO. El enlazador de
    /// configuracion de .NET no REEMPLAZA un array que ya trae valores: le ANADE los del
    /// appsettings. Con un valor por defecto no vacio, poner [150, 300, 600] en la
    /// configuracion daba [150, 300, 600, 150, 300, 600], y sobre todo era imposible
    /// ACORTAR la lista: pedir [300] habria dado [150, 300, 600, 300]. Dejando el defecto
    /// vacio, lo que diga el appsettings es lo que manda, que es lo que espera cualquiera
    /// que toque el archivo.
    /// </summary>
    public int[] DpiQr { get; set; } = Array.Empty<int>();

    /// <summary>Resoluciones que se usan cuando <see cref="DpiQr"/> no trae ninguna.</summary>
    public static readonly int[] DpiQrPorDefecto = { 200 };

    /// <summary>
    /// Modos de segmentacion del OCR, en orden, parando en el primero que encuentre la MRZ.
    /// Vacio usa <see cref="ModosSegmentacionPorDefecto"/>.
    ///
    /// Mismo motivo que la escalera de DPI: no hay un modo bueno para todos los escaneos, y
    /// cual funciona depende de como quedo la tarjeta dentro de la hoja. Se deja en
    /// configuracion para poder recalibrarlo sin recompilar.
    /// </summary>
    public ModoSegmentacion[] ModosSegmentacion { get; set; } = Array.Empty<ModoSegmentacion>();

    /// <summary>Modos que se usan cuando <see cref="ModosSegmentacion"/> no trae ninguno.</summary>
    public static readonly ModoSegmentacion[] ModosSegmentacionPorDefecto =
        { ModoSegmentacion.Automatica, ModoSegmentacion.BloqueUnico };

    /// <summary>
    /// Cuando no se pudo leer la MRZ, deducir la fecha de vencimiento de la fecha de
    /// emision que si trae el QR: 31 de diciembre del ano de emision mas diez.
    ///
    /// NO ES UNA REGLA EXACTA, y por eso es un interruptor y no codigo fijo. Contrastada
    /// sobre las 24 credenciales del lote real que traian las dos fechas, cuadro en 22. Las
    /// dos que no son reposiciones: al reponer una credencial perdida se emite una nueva
    /// pero se conserva el vencimiento de la original, asi que la diferencia deja de ser de
    /// diez anos (una emitida en 2024 vencia en 2028) y no hay nada en el QR que lo delate.
    ///
    /// La fecha deducida sale marcada con <see cref="UmbralesIneOpciones.ConfianzaVencimientoEstimado"/>
    /// y con una advertencia. Nunca pisa una fecha leida de la MRZ: solo rellena el hueco.
    /// </summary>
    public bool EstimarVencimientoDesdeEmision { get; set; } = true;

    public string Idioma { get; set; } = "spa";

    /// <summary>
    /// Conjunto al que se acota el OCR de la MRZ. Vacio lo desactiva.
    ///
    /// AVISO, y esto esta medido en este mismo repositorio: con el motor LSTM de Tesseract
    /// 4/5 la lista blanca BAJA la confianza de forma consistente (ver la nota de
    /// ListaBlancaCurp en CurpOpciones, 0.94 -> 0.26 en un documento limpio). No se activa
    /// por defecto por eso.
    ///
    /// Se deja configurable porque la MRZ es un caso mas favorable que el de CURP: el
    /// alfabeto real son 37 simbolos y el texto no tiene ninguna palabra de diccionario que
    /// el modelo de lenguaje pueda intentar imponer. Merece medirse sobre un lote real
    /// antes de darlo por bueno o por malo.
    /// </summary>
    public string ListaBlancaMrz { get; set; } = string.Empty;

    /// <summary>
    /// Corregir inclinacion antes del OCR. Importa mas aqui que en CURP: una foto de campo casi
    /// nunca viene recta.
    ///
    /// NO SIRVE PARA LO QUE PARECE, Y ESTA MEDIDO. Sobre un lote real de 41 identificaciones:
    ///
    ///     enderezado estimado (asi)      30 MRZ integras
    ///     sin enderezar                  27
    ///     enderezado con el angulo REAL  27
    ///        que reporta el QR del reverso
    ///
    /// Es decir: el angulo que estima la proyeccion de tinta sale PEOR que el verdadero si se
    /// mira como geometria, y aun asi da mas lecturas buenas. La unica explicacion que encaja
    /// es que lo que ayuda no sea enderezar sino REMUESTREAR: la interpolacion es un filtro
    /// paso bajo, y sobre un escaneo sucio le quita al motor LSTM el ruido de alta frecuencia
    /// que le estorba. AEGN001214 lo demuestra: su QR marca 0.0 grados —esta recto— y sin
    /// remuestreo su MRZ no se lee.
    ///
    /// Consecuencia practica: esto es un desenfoque afortunado disfrazado de correccion
    /// geometrica. Cambiarlo por el angulo del QR "porque es el correcto" cuesta 5 expedientes
    /// y ya se probo. Si algun dia molesta, lo que toca es un suavizado explicito antes del
    /// OCR, no un angulo mejor.
    /// </summary>
    public bool CorregirInclinacion { get; set; } = true;

    /// <summary>Angulo maximo que se intenta corregir, en grados.</summary>
    public double InclinacionMaximaGrados { get; set; } = 8.0;

    /// <summary>
    /// Binarizacion por Otsu antes del OCR. Desactivada por defecto, mismo motivo que en el
    /// lector de CURP: el motor LSTM hace su propio umbralizado adaptativo y darle una
    /// imagen ya binarizada le quita la informacion de grises.
    /// </summary>
    public bool Binarizar { get; set; } = false;

    /// <summary>
    /// Reintentar con la pagina girada 180 grados cuando no aparece la MRZ.
    ///
    /// Quien copia una credencial deja el anverso derecho y el reverso boca abajo en la
    /// misma hoja. Medido sobre un lote real de identificaciones de campo, es la causa mas
    /// frecuente de que no se encuentre la MRZ pese a que la imagen es perfectamente
    /// legible para una persona.
    ///
    /// Cuesta una pasada de OCR extra, y solo se paga en los documentos que ya habian
    /// fallado sin ella.
    /// </summary>
    public bool ReintentarGirado { get; set; } = true;

    /// <summary>
    /// Recortar a las regiones con tinta de la pagina y pasarles el OCR ANTES de intentarlo
    /// sobre la pagina completa.
    ///
    /// Era al reves: el recorte se probaba solo cuando la pagina completa fallaba. El orden
    /// se invirtio porque el coste del OCR es proporcional a los pixeles que se le dan, y la
    /// credencial ocupa alrededor del 8 % de una hoja carta. Medido sobre un lote real de
    /// campo, las pasadas sobre la pagina entera se llevaban un tercio del tiempo de OCR del
    /// peor documento sin encontrar nada en el.
    ///
    /// La pagina completa sigue existiendo como respaldo, y ademas se prefiere cualquier
    /// resultado cuyos digitos verificadores cuadren venga de donde venga: el recorte es la
    /// parte mas fragil del proceso y sobre un fondo sucio no devuelve ninguna region.
    ///
    /// En false se salta el recorte por completo y solo queda la pagina completa.
    /// </summary>
    public bool RecortarRegiones { get; set; } = true;

    /// <summary>
    /// Resolucion maxima a la que se intenta el OCR sobre la PAGINA COMPLETA. Por encima de
    /// ella, esa resolucion solo se gasta en los recortes.
    ///
    /// 300 y no 600 porque a 600 DPI una hoja carta son 34 MP y cada pasada cuesta del orden
    /// de 5 segundos, con dos modos de segmentacion y su reintento girado. Medido sobre los
    /// documentos dificiles de un lote real, esas pasadas no encontraron ni una MRZ: cuando
    /// la tarjeta es pequena dentro de la hoja, lo que hace falta es recortar, y para eso
    /// esta el recorte, que si aprovecha los 600 DPI sobre una imagen mucho menor.
    ///
    /// Subirlo a 600 devuelve el comportamiento anterior si algun lote lo desmiente.
    /// </summary>
    public int DpiMaximoPaginaCompleta { get; set; } = 300;

    /// <summary>
    /// Nivel de gris (0-255) por encima del cual un pixel se considera fondo al buscar la
    /// region de la credencial.
    ///
    /// 235 y no 255 porque el fondo de un escaneo real nunca es blanco puro: hay sombra del
    /// escaner y papel amarillento. Demasiado alto y todo es contenido, con lo que la caja
    /// detectada es la pagina entera y el recorte no sirve de nada; demasiado bajo y se
    /// recorta parte de la tarjeta. A recalibrar con escaneos de campo.
    /// </summary>
    public int UmbralBlanco { get; set; } = 235;

    /// <summary>Margen en pixeles que se deja alrededor de la region detectada.</summary>
    public int MargenRecorte { get; set; } = 12;

    /// <summary>Banda de la MRZ deducida de la posicion del QR. Ver <see cref="BandaMrzOpciones"/>.</summary>
    public BandaMrzOpciones BandaMrz { get; set; } = new();

    /// <summary>
    /// Area minima de una region para considerarla una credencial, como fraccion del area
    /// de la pagina.
    ///
    /// Sirve para descartar la mota de polvo y la pelusa del escaner, que salen como
    /// regiones de unos pocos pixeles. En el escaneo de referencia la credencial ocupa el
    /// 8 % del area de la hoja, asi que 0.02 deja margen de sobra para una foto donde la
    /// tarjeta salga mas pequena y sigue matando el ruido.
    /// </summary>
    public double FraccionMinimaRegion { get; set; } = 0.02;
}
