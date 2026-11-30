namespace Redabi.Curp.Contratos;

/// <summary>
/// Una pagina rasterizada. Lleva PNG en byte[] a proposito: ningun contrato de este
/// modulo expone tipos de SkiaSharp, PDFium ni Tesseract, para poder cambiar de motor
/// sin tocar la logica de validacion.
/// </summary>
public sealed record ImagenPagina(int Pagina, int Ancho, int Alto, byte[] Png);

/// <summary>Extraccion de la capa de texto nativa, sin rasterizar.</summary>
public interface IPdfTextoNativo
{
    /// <summary>Devuelve null si el PDF no trae capa de texto aprovechable.</summary>
    Task<string?> ExtraerAsync(Stream pdf, CancellationToken ct = default);

    /// <summary>Numero de paginas. Se usa en la validacion de entrada, antes de rasterizar nada.</summary>
    Task<int> ContarPaginasAsync(Stream pdf, CancellationToken ct = default);
}

public interface IPdfRasterizador
{
    Task<IReadOnlyList<ImagenPagina>> RasterizarAsync(
        Stream pdf, int dpi, int maxPaginas, CancellationToken ct = default);

    /// <summary>Reescala y comprime a JPEG para devolverlo al frontend.</summary>
    byte[] AJpeg(ImagenPagina imagen, int anchoMaximo, int calidad);
}

public interface ILectorQr
{
    /// <summary>Todos los simbolos decodificados de la imagen. Vacio si no hay QR legible.</summary>
    IReadOnlyList<CodigoLeido> Decodificar(ImagenPagina imagen, CancellationToken ct = default);
}

/// <summary>
/// Un simbolo decodificado y como estaba puesto en la imagen.
/// </summary>
/// <param name="Texto">El payload.</param>
/// <param name="RotacionGrados">
/// Giro del simbolo dentro de la imagen, en grados y en sentido HORARIO: 0 es derecho, 180
/// boca abajo, 90 tumbado hacia la derecha. Se mide sobre el borde superior del simbolo, que
/// el decodificador orienta con los patrones de busqueda, asi que dice como esta puesto el
/// papel y no solo donde cae el codigo.
///
/// POR QUE VIAJA CON EL PAYLOAD. En el reverso de una credencial el QR esta impreso en una
/// posicion fija de la tarjeta, asi que su giro ES el giro de la tarjeta. Sale gratis —el
/// decodificador ya lo calculo para poder leer el simbolo— y ahorra tener que adivinarlo
/// despues volviendo a pasar el OCR sobre la pagina girada.
///
/// null cuando el lector no sabe decirlo. Quien lo use tiene que tratar ese caso como
/// "no se sabe", nunca como "esta derecho".
/// </param>
/// <param name="Caja">
/// Rectangulo que ocupa el simbolo en la imagen, en pixeles de ESA imagen. null cuando el
/// lector no lo sabe.
///
/// Sirve para dos cosas que no salen de ningun otro sitio: la posicion, que ancla el resto
/// del documento, y el LADO del simbolo, que da la escala. Un QR de tamano fijo impreso en
/// una tarjeta convierte cualquier medida de la tarjeta en multiplos de ese lado, y eso vale
/// igual a 150 que a 600 DPI.
/// </param>
public sealed record CodigoLeido(string Texto, double? RotacionGrados, CajaCodigo? Caja = null);

/// <summary>Rectangulo de un simbolo en la imagen, en pixeles.</summary>
public sealed record CajaCodigo(int X0, int Y0, int X1, int Y1)
{
    public int Ancho => X1 - X0;
    public int Alto => Y1 - Y0;

    /// <summary>Lado del simbolo. Se toma el mayor de los dos porque un QR es cuadrado y el
    /// menor se acorta con la perspectiva de una foto.</summary>
    public double Lado => Math.Max(Ancho, Alto);
}

/// <param name="CorregirInclinacion">Estimar y corregir el angulo del texto antes del OCR.</param>
/// <param name="InclinacionMaximaGrados">Angulo maximo que se intenta corregir.</param>
/// <param name="Binarizar">Umbralizado de Otsu. Ver la nota de CurpOpciones antes de activarlo.</param>
/// <param name="RecorteSuperior">
/// Fraccion de la altura, contada desde arriba, donde empieza la zona util (0.0 - 1.0).
/// </param>
/// <param name="RecorteInferior">
/// Fraccion de la altura donde termina la zona util. Con 1.0 no se recorta nada.
///
/// El recorte se aplica SOLO al camino del OCR. El codigo QR se lee siempre sobre la
/// pagina completa y sin preprocesar, asi que recortar no puede hacerle perder el QR
/// aunque este en la mitad de abajo.
/// </param>
public sealed record OpcionesPreproceso(
    bool CorregirInclinacion,
    double InclinacionMaximaGrados,
    bool Binarizar,
    double RecorteSuperior = 0.0,
    double RecorteInferior = 1.0);

public interface IPreprocesadorImagen
{
    /// <summary>Recorte, escala de grises, correccion de inclinacion y binarizacion.</summary>
    ImagenPagina Preparar(ImagenPagina origen, OpcionesPreproceso opciones);
}

/// <param name="Idioma">Codigo de idioma de Tesseract, por ejemplo "spa".</param>
/// <param name="ListaBlancaCaracteres">
/// Acota el conjunto reconocido. Aviso: con el motor LSTM (por defecto en Tesseract 4/5)
/// la lista blanca es una sugerencia, no una garantia; la implementacion filtra ademas
/// el texto de salida.
/// </param>
/// <param name="Segmentacion">
/// Como debe repartir la pagina el motor. Ver <see cref="ModoSegmentacion"/>. Se anadio
/// como parametro OPCIONAL, con el valor que ya estaba fijo en el codigo, para no cambiar
/// el comportamiento de ninguna llamada existente.
/// </param>
public sealed record OcrPeticion(
    string Idioma,
    string? ListaBlancaCaracteres = null,
    ModoSegmentacion Segmentacion = ModoSegmentacion.Automatica);

/// <summary>
/// Como reparte el motor la imagen antes de reconocerla.
///
/// Importa mas de lo que parece y es el motivo de que esto sea configurable: el analisis
/// automatico de Tesseract busca la estructura de una PAGINA de texto (columnas, parrafos,
/// titulos). Una franja de tres renglones de OCR-B suelta sobre fondo liso no se parece a
/// eso, y el analisis la descarta como si fuera ruido: el motor no devuelve la MRZ, no
/// porque la lea mal, sino porque ni siquiera intenta leerla.
///
/// Es un enum propio y no el PageSegMode de Tesseract porque estos contratos no dejan
/// escapar tipos de las librerias: quien los implemente traduce.
/// </summary>
public enum ModoSegmentacion
{
    /// <summary>Analisis automatico. Lo adecuado para un documento completo.</summary>
    Automatica = 0,

    /// <summary>La imagen entera es un unico bloque de texto. Para una franja ya recortada.</summary>
    BloqueUnico = 1,

    /// <summary>Texto disperso, sin estructura. Para una tarjeta suelta en una hoja vacia.</summary>
    TextoDisperso = 2,
}

public sealed record OcrResultado(string Texto, double ConfianzaMedia);

public interface IOcrEngine
{
    Task<OcrResultado> ReconocerAsync(ImagenPagina imagen, OcrPeticion peticion, CancellationToken ct = default);
}
