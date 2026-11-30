using PDFtoImage;
using Redabi.Curp.Contratos;
using SkiaSharp;

namespace Redabi.Curp.Infraestructura;

/// <summary>
/// Rasterizado con PDFium a traves de PDFtoImage (MIT). Los binarios nativos vienen en
/// el propio paquete NuGet: no hay que instalar Ghostscript ni nada mas en la maquina.
///
/// Es tambien de donde sale SkiaSharp, que se reutiliza en el preproceso de imagen y
/// en la compresion a JPEG para el frontend. Una dependencia, tres usos.
///
/// AVISO DE MANTENIMIENTO: la firma de PDFtoImage.Conversion ha cambiado entre versiones
/// mayores. Toda la superficie de contacto con la libreria esta contenida en el metodo
/// RenderizarPagina de esta clase, a proposito: si al actualizar el paquete cambia la
/// API, solo hay que tocar ahi.
/// </summary>
public sealed class PdfiumRasterizador : IPdfRasterizador
{
    public Task<IReadOnlyList<ImagenPagina>> RasterizarAsync(
        Stream pdf, int dpi, int maxPaginas, CancellationToken ct = default)
    {
        if (pdf.CanSeek) pdf.Position = 0;

        using var ms = new MemoryStream();
        pdf.CopyTo(ms);
        var bytes = ms.ToArray();

        var paginas = new List<ImagenPagina>();
        var indice = 0;

        foreach (var bitmap in RenderizarPaginas(bytes, dpi))
        {
            using (bitmap)
            {
                if (indice >= maxPaginas) break;
                ct.ThrowIfCancellationRequested();

                paginas.Add(new ImagenPagina(
                    indice + 1, bitmap.Width, bitmap.Height, ACodificar(bitmap, SKEncodedImageFormat.Png, 100)));
            }

            indice++;
        }

        return Task.FromResult<IReadOnlyList<ImagenPagina>>(paginas);
    }

    /// <summary>
    /// Unico punto de contacto con la API de PDFtoImage.
    ///
    /// Se usa ToImages y no ToImage por pagina: la sobrecarga ToImage(byte[], int, ...)
    /// esta marcada como obsoleta en 4.1 y la enumeracion es perezosa, asi que cortar
    /// en maxPaginas no renderiza el resto. El numero de paginas ya viene acotado por
    /// ValidadorEntradaPdf antes de llegar aqui.
    /// </summary>
    private static IEnumerable<SKBitmap> RenderizarPaginas(byte[] pdf, int dpi)
        // CA1416: PDFtoImage declara soporte para Windows, Linux, macOS y Android 31+.
        // Como la libreria no declara plataforma, el analizador no puede descartar
        // navegador, iOS o tvOS. Este modulo corre en un servidor ASP.NET on-premise,
        // asi que esas tres no aplican. Se suprime aqui y no en el csproj para que la
        // supresion siga siendo visible si alguien mueve esta llamada.
#pragma warning disable CA1416
        => Conversion.ToImages(pdf, password: null, options: new RenderOptions(Dpi: dpi));
#pragma warning restore CA1416

    public byte[] AJpeg(ImagenPagina imagen, int anchoMaximo, int calidad)
    {
        using var original = SKBitmap.Decode(imagen.Png);
        if (original is null) return Array.Empty<byte>();

        if (original.Width <= anchoMaximo)
            return ACodificar(original, SKEncodedImageFormat.Jpeg, calidad);

        var alto = (int)Math.Round(original.Height * (anchoMaximo / (double)original.Width));
        var destino = new SKImageInfo(anchoMaximo, Math.Max(1, alto));

        using var reescalada = original.Resize(destino, SKFilterQuality.Medium);
        return reescalada is null
            ? ACodificar(original, SKEncodedImageFormat.Jpeg, calidad)
            : ACodificar(reescalada, SKEncodedImageFormat.Jpeg, calidad);
    }

    internal static byte[] ACodificar(SKBitmap bitmap, SKEncodedImageFormat formato, int calidad)
    {
        if (formato == SKEncodedImageFormat.Png && ComprimirPngRapido(bitmap) is { } png) return png;

        using var imagen = SKImage.FromBitmap(bitmap);
        using var datos = imagen.Encode(formato, calidad);
        return datos?.ToArray() ?? Array.Empty<byte>();
    }

    /// <summary>
    /// PNG con la compresion al minimo. Devuelve null si Skia no puede, y entonces se cae
    /// al camino normal.
    ///
    /// POR QUE. El PNG aqui no es un formato de entrega: es como viajan las imagenes entre
    /// las etapas del pipeline, y ninguna de ellas lo guarda ni lo manda por la red. Cada
    /// paso (preproceso, giro, recorte) descomprime y vuelve a comprimir la pagina entera,
    /// y a 600 DPI una hoja carta son 34 MP. Medido sobre el peor documento de un lote real
    /// de campo, ese ida y vuelta se llevaba el 18 % de los 105 segundos del analisis.
    ///
    /// El nivel de zlib no cambia un solo pixel —PNG es sin perdida a cualquier nivel—, solo
    /// cuanto ocupa en memoria un buffer que vive milisegundos. El unico PNG que sale del
    /// modulo es la vista previa, y esa va en JPEG por otro camino.
    ///
    /// NoFilters ademas evita el prefiltrado por filas, que es la otra mitad del coste y
    /// solo sirve para que comprima mejor.
    /// </summary>
    private static byte[]? ComprimirPngRapido(SKBitmap bitmap)
    {
        using var pixeles = bitmap.PeekPixels();
        if (pixeles is null) return null;

        using var flujo = new SKDynamicMemoryWStream();
        var opciones = new SKPngEncoderOptions(SKPngEncoderFilterFlags.NoFilters, zLibLevel: 1);

        if (!pixeles.Encode(flujo, opciones)) return null;

        using var datos = flujo.DetachAsData();
        return datos?.ToArray();
    }
}
