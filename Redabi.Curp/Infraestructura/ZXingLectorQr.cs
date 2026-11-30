using Redabi.Curp.Contratos;
using SkiaSharp;
using ZXing;
using ZXing.Common;

namespace Redabi.Curp.Infraestructura;

/// <summary>
/// Decodificacion de QR con ZXing.Net (Apache 2.0, gestionado).
///
/// Se alimenta con pixeles crudos en lugar de usar los bindings de imagen de ZXing:
/// asi el modulo no arrastra un paquete mas y el mismo codigo sirve venga la imagen de
/// donde venga.
///
/// Importante: hay que pasarle la imagen SIN binarizar. ZXing hace su propia
/// binarizacion adaptativa, que es mejor que un Otsu global para un codigo de barras;
/// pasarle la imagen ya binarizada empeora la tasa de deteccion en escaneos con
/// iluminacion desigual.
/// </summary>
public sealed class ZXingLectorQr : ILectorQr
{
    /// <remarks>
    /// Devuelve siempre <c>RotacionGrados = null</c>. Este lector usa AutoRotate, asi que el
    /// texto que entrega ya puede venir de una pasada girada y sus ResultPoints no dicen
    /// respecto a que orientacion. Antes que arriesgar un angulo equivocado —que haria girar
    /// la pagina justo al reves— declara que no lo sabe, y quien llame se las arregla como
    /// antes. El lector registrado en produccion es <see cref="ZXingCppLectorQr"/>, que si lo
    /// sabe.
    /// </remarks>
    public IReadOnlyList<CodigoLeido> Decodificar(ImagenPagina imagen, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        using var bitmap = SKBitmap.Decode(imagen.Png);
        if (bitmap is null) return Array.Empty<CodigoLeido>();

        var ancho = bitmap.Width;
        var alto = bitmap.Height;
        var rgb = ARgb24(bitmap);

        var payloads = new List<string>();
        var vistos = new HashSet<string>(StringComparer.Ordinal);

        // Dos pasadas: normal e invertida. Los escaneos en negativo y los QR impresos en
        // blanco sobre fondo oscuro son raros pero existen, y la pasada extra es barata.
        foreach (var pixeles in new[] { rgb, Invertir(rgb) })
        {
            ct.ThrowIfCancellationRequested();

            var fuente = new RGBLuminanceSource(pixeles, ancho, alto, RGBLuminanceSource.BitmapFormat.RGB24);

            foreach (var resultado in DecodificarTodos(fuente))
            {
                if (string.IsNullOrWhiteSpace(resultado)) continue;
                if (vistos.Add(resultado)) payloads.Add(resultado);
            }

            if (payloads.Count > 0) break;   // con la pasada normal suele bastar
        }

        return payloads.Select(p => new CodigoLeido(p, null)).ToArray();
    }

    private static IEnumerable<string> DecodificarTodos(LuminanceSource fuente)
    {
        var lector = new BarcodeReaderGeneric
        {
            AutoRotate = true,
            Options = new DecodingOptions
            {
                // TryHarder cuesta tiempo pero es justo lo que hace falta en un escaneo
                // torcido o con poco contraste, que es el caso habitual aqui.
                TryHarder = true,
                PossibleFormats = new List<BarcodeFormat> { BarcodeFormat.QR_CODE },
            },
        };

        // Puede haber mas de un codigo en la pagina; se devuelven todos y ya filtrara
        // por patron quien llame.
        var multiples = lector.DecodeMultiple(fuente);
        if (multiples is { Length: > 0 })
        {
            foreach (var r in multiples)
            {
                if (r?.Text is { } texto) yield return texto;
            }
            yield break;
        }

        var unico = lector.Decode(fuente);
        if (unico?.Text is { } textoUnico) yield return textoUnico;
    }

    private static byte[] ARgb24(SKBitmap bitmap)
    {
        var ancho = bitmap.Width;
        var alto = bitmap.Height;
        var rgb = new byte[ancho * alto * 3];
        var i = 0;

        for (var y = 0; y < alto; y++)
        {
            for (var x = 0; x < ancho; x++)
            {
                var c = bitmap.GetPixel(x, y);
                rgb[i++] = c.Red;
                rgb[i++] = c.Green;
                rgb[i++] = c.Blue;
            }
        }

        return rgb;
    }

    private static byte[] Invertir(byte[] rgb)
    {
        var invertido = new byte[rgb.Length];
        for (var i = 0; i < rgb.Length; i++) invertido[i] = (byte)(255 - rgb[i]);
        return invertido;
    }
}
