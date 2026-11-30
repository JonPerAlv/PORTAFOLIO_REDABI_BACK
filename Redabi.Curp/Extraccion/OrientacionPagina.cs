using Redabi.Curp.Contratos;
using Redabi.Curp.Infraestructura;
using SkiaSharp;

namespace Redabi.Curp.Extraccion;

/// <summary>
/// Giro de 180 grados de una pagina rasterizada.
///
/// POR QUE HACE FALTA. Cuando alguien copia una credencial pone el anverso en el cristal,
/// escanea, le da la vuelta a la tarjeta sobre su eje horizontal y vuelve a escanear en la
/// misma hoja. El resultado es una hoja con el anverso derecho y el reverso BOCA ABAJO, y
/// es un formato muy comun en los expedientes: medido sobre un lote real de 41
/// identificaciones de campo, es la causa mas frecuente de que no se encuentre la MRZ.
///
/// El sintoma en el texto del OCR es inconfundible una vez que se ha visto: la MRZ sale
/// como algo tipo "S6L8066S508180&gt;&gt;1875S56...LX3W0I", donde "LX3W0I" es "IDMEX" leido del
/// reves, con la D convertida en 0, la E en 3 y la M en W.
///
/// POR QUE NO SE USA LA DETECCION DE ORIENTACION DE TESSERACT. Existe, se llama OSD, y el
/// osd.traineddata esta en la carpeta. Pero activarla obliga a cambiar el PageSegMode de
/// <see cref="TesseractOcrEngine"/>, que es una clase COMPARTIDA con el lector de
/// constancias de CURP: seria cambiarle el comportamiento a un modulo que hoy funciona,
/// para arreglar un problema que no tiene. Girar y reintentar cuesta una pasada de OCR
/// extra, y solo se paga en los documentos que ya habian fallado.
/// </summary>
internal static class OrientacionPagina
{
    /// <summary>
    /// Devuelve la pagina girada un multiplo de 90 grados en sentido horario.
    ///
    /// Solo cuadrantes: un giro de 90 o 270 intercambia ancho y alto y no interpola ni un
    /// pixel, asi que no degrada la imagen. Para un angulo cualquiera esta el enderezado del
    /// preprocesador, que si remuestrea.
    ///
    /// Devuelve la misma pagina para 0 grados, y null si el angulo no es multiplo de 90 o la
    /// imagen no se puede decodificar.
    /// </summary>
    public static ImagenPagina? Girar(ImagenPagina pagina, int grados)
    {
        var horario = (((grados % 360) + 360) % 360);
        if (horario == 0) return pagina;
        if (horario % 90 != 0) return null;

        using var origen = SKBitmap.Decode(pagina.Png);
        if (origen is null) return null;

        // Un cuarto de vuelta pone el alto donde estaba el ancho. Dejar el tamano original
        // recortaria la pagina por los lados sin avisar.
        var intercambia = horario is 90 or 270;
        var ancho = intercambia ? origen.Height : origen.Width;
        var alto = intercambia ? origen.Width : origen.Height;

        using var destino = new SKBitmap(ancho, alto, origen.ColorType, origen.AlphaType);
        using (var lienzo = new SKCanvas(destino))
        {
            // Llevar el origen al centro del DESTINO, girar, y retroceder medio ORIGEN: asi
            // el centro de la imagen de partida cae en el centro de la de llegada, que es lo
            // unico que tiene que cumplirse para cualquiera de los tres cuadrantes.
            lienzo.Translate(ancho / 2f, alto / 2f);
            lienzo.RotateDegrees(horario);
            lienzo.Translate(-origen.Width / 2f, -origen.Height / 2f);
            lienzo.DrawBitmap(origen, 0, 0);
        }

        return pagina with
        {
            Ancho = ancho,
            Alto = alto,
            Png = PdfiumRasterizador.ACodificar(destino, SKEncodedImageFormat.Png, 100),
        };
    }
}
