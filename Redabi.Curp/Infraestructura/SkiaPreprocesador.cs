using Redabi.Curp.Contratos;
using SkiaSharp;

namespace Redabi.Curp.Infraestructura;

/// <summary>
/// Preproceso de imagen antes del OCR: escala de grises, correccion de inclinacion y
/// binarizacion por Otsu.
///
/// Se hace con SkiaSharp (MIT), que ya entra como dependencia del rasterizador, mas
/// unas ochenta lineas de Otsu y deskew escritas a mano. Las dos alternativas obvias
/// se descartaron a proposito:
///
///   - SixLabors.ImageSharp v3 o superior tiene licencia dividida y exige licencia
///     comercial por encima de un umbral de facturacion. Es una trampa legal en un
///     proyecto de la administracion publica.
///   - OpenCvSharp4 trae unos 40 MB de binarios nativos para tres operaciones.
///
/// Otsu y deskew son algoritmos de manual, no investigacion: no justifican ninguna
/// de las dos.
/// </summary>
public sealed class SkiaPreprocesador : IPreprocesadorImagen
{
    /// <summary>Paso angular de la busqueda de inclinacion, en grados.</summary>
    private const double PasoAngulo = 0.25;

    /// <summary>Ancho al que se reduce la imagen para buscar el angulo. Solo para medir.</summary>
    private const int AnchoAnalisis = 800;

    public ImagenPagina Preparar(ImagenPagina origen, OpcionesPreproceso opciones)
    {
        using var bitmap = SKBitmap.Decode(origen.Png);
        if (bitmap is null) return origen;

        var ancho = bitmap.Width;
        var alto = bitmap.Height;

        var grises = AEscalaDeGrises(bitmap);

        // El recorte va primero: todo lo que venga despues (inclinacion, Otsu) se calcula
        // sobre la zona util, no sobre la pagina entera. Importa, porque el histograma de
        // Otsu y el perfil de proyeccion cambian bastante si se incluye el pie legal.
        (grises, alto) = Recortar(grises, ancho, alto, opciones);

        if (opciones.CorregirInclinacion)
        {
            var angulo = EstimarInclinacion(grises, ancho, alto, opciones.InclinacionMaximaGrados);
            if (Math.Abs(angulo) >= PasoAngulo)
            {
                grises = Rotar(grises, ancho, alto, -angulo);
            }
        }

        if (opciones.Binarizar)
        {
            var umbral = UmbralOtsu(grises);
            for (var i = 0; i < grises.Length; i++) grises[i] = grises[i] > umbral ? (byte)255 : (byte)0;
        }

        using var resultado = DesdeGrises(grises, ancho, alto);

        // El Alto se actualiza porque el recorte lo cambia: dejarlo con el valor original
        // haria que cualquier calculo posterior sobre la imagen fuese sobre una mentira.
        return origen with
        {
            Alto = alto,
            Png = PdfiumRasterizador.ACodificar(resultado, SKEncodedImageFormat.Png, 100),
        };
    }

    // ---------------------------------------------------------------------------------
    /// <summary>
    /// Recorta la banda vertical util. Devuelve los pixeles originales sin copiar cuando
    /// no hay nada que recortar, que es el caso por defecto.
    ///
    /// Solo recorta en vertical: el ancho de una constancia se aprovecha entero y recortar
    /// en horizontal solo anadiria una forma mas de perder un campo.
    /// </summary>
    internal static (byte[] Pixeles, int Alto) Recortar(
        byte[] grises, int ancho, int alto, OpcionesPreproceso opciones)
    {
        var desde = Math.Clamp(opciones.RecorteSuperior, 0.0, 1.0);
        var hasta = Math.Clamp(opciones.RecorteInferior, 0.0, 1.0);

        if (hasta <= desde) return (grises, alto);           // configuracion incoherente: no se recorta
        if (desde <= 0.0 && hasta >= 1.0) return (grises, alto);

        var y0 = (int)Math.Floor(alto * desde);
        var y1 = (int)Math.Ceiling(alto * hasta);

        y0 = Math.Clamp(y0, 0, alto - 1);
        y1 = Math.Clamp(y1, y0 + 1, alto);

        var altoUtil = y1 - y0;
        if (altoUtil >= alto) return (grises, alto);

        var destino = new byte[ancho * altoUtil];
        Array.Copy(grises, y0 * ancho, destino, 0, destino.Length);

        return (destino, altoUtil);
    }

    /// <summary>Luminancia perceptual (Rec. 601), la misma que usa ZXing internamente.</summary>
    /// <summary>
    /// Convierte a grises leyendo el buffer de pixeles de una vez.
    ///
    /// Antes se llamaba a GetPixel una vez por pixel. En una pagina a 400 DPI eso son mas
    /// de quince millones de llamadas gestionadas por documento, cada una construyendo un
    /// SKColor, y esta funcion la usan las dos rutas caras: el QR y el OCR. Leer el buffer
    /// crudo da exactamente el mismo resultado.
    ///
    /// Se mantiene el camino por GetPixel para formatos de color raros: es correcto para
    /// cualquiera, solo que lento, y prefiero eso a fallar ante un PDF con un espacio de
    /// color que no habiamos visto.
    /// </summary>
    internal static byte[] AEscalaDeGrises(SKBitmap bitmap)
    {
        var ancho = bitmap.Width;
        var alto = bitmap.Height;
        var grises = new byte[ancho * alto];

        ReadOnlySpan<byte> pixeles;
        unsafe
        {
            pixeles = new ReadOnlySpan<byte>((void*)bitmap.GetPixels(), bitmap.RowBytes * alto);
        }
        var bytesPorPixel = bitmap.BytesPerPixel;
        var filaBytes = bitmap.RowBytes;

        // Desplazamientos de cada canal dentro del pixel, segun el formato.
        int rojo, verde, azul;
        switch (bitmap.ColorType)
        {
            case SKColorType.Bgra8888:
                (azul, verde, rojo) = (0, 1, 2);
                break;
            case SKColorType.Rgba8888:
            case SKColorType.Rgb888x:
                (rojo, verde, azul) = (0, 1, 2);
                break;
            case SKColorType.Gray8:
                // Ya es luminancia: se copia fila a fila y no hay nada que ponderar.
                for (var y = 0; y < alto; y++)
                {
                    pixeles.Slice(y * filaBytes, ancho).CopyTo(grises.AsSpan(y * ancho, ancho));
                }

                return grises;
            default:
                return PorGetPixel(bitmap, grises, ancho, alto);
        }

        if (pixeles.Length < ((alto - 1) * filaBytes) + (ancho * bytesPorPixel))
        {
            return PorGetPixel(bitmap, grises, ancho, alto);
        }

        for (var y = 0; y < alto; y++)
        {
            var origen = y * filaBytes;
            var destino = y * ancho;

            for (var x = 0; x < ancho; x++)
            {
                var p = origen + (x * bytesPorPixel);
                grises[destino + x] = (byte)(
                    ((pixeles[p + rojo] * 299) + (pixeles[p + verde] * 587) + (pixeles[p + azul] * 114)) / 1000);
            }
        }

        return grises;
    }

    private static byte[] PorGetPixel(SKBitmap bitmap, byte[] grises, int ancho, int alto)
    {
        for (var y = 0; y < alto; y++)
        {
            for (var x = 0; x < ancho; x++)
            {
                var c = bitmap.GetPixel(x, y);
                grises[(y * ancho) + x] = (byte)((c.Red * 299 + c.Green * 587 + c.Blue * 114) / 1000);
            }
        }

        return grises;
    }

    internal static SKBitmap DesdeGrises(byte[] grises, int ancho, int alto)
    {
        var bitmap = new SKBitmap(ancho, alto, SKColorType.Gray8, SKAlphaType.Opaque);
        var destino = bitmap.GetPixels();

        if (destino == IntPtr.Zero)
        {
            // Gray8 no siempre esta disponible segun el backend; se cae a RGBA.
            bitmap.Dispose();
            bitmap = new SKBitmap(ancho, alto, SKColorType.Rgba8888, SKAlphaType.Opaque);
            for (var y = 0; y < alto; y++)
            {
                for (var x = 0; x < ancho; x++)
                {
                    var v = grises[(y * ancho) + x];
                    bitmap.SetPixel(x, y, new SKColor(v, v, v));
                }
            }
            return bitmap;
        }

        System.Runtime.InteropServices.Marshal.Copy(grises, 0, destino, grises.Length);
        return bitmap;
    }

    // ---------------------------------------------------------------------------------
    /// <summary>
    /// Umbral de Otsu: el que maximiza la varianza entre las dos clases del histograma.
    /// Es el algoritmo estandar de binarizacion global y no necesita parametros.
    /// </summary>
    internal static byte UmbralOtsu(byte[] grises)
    {
        Span<int> histograma = stackalloc int[256];
        foreach (var v in grises) histograma[v]++;

        var total = grises.Length;
        long sumaTotal = 0;
        for (var i = 0; i < 256; i++) sumaTotal += (long)i * histograma[i];

        long sumaFondo = 0;
        var pesoFondo = 0;
        var mejorVarianza = -1.0;
        byte mejorUmbral = 127;

        for (var t = 0; t < 256; t++)
        {
            pesoFondo += histograma[t];
            if (pesoFondo == 0) continue;

            var pesoFrente = total - pesoFondo;
            if (pesoFrente == 0) break;

            sumaFondo += (long)t * histograma[t];

            var mediaFondo = sumaFondo / (double)pesoFondo;
            var mediaFrente = (sumaTotal - sumaFondo) / (double)pesoFrente;
            var diferencia = mediaFondo - mediaFrente;
            var varianza = (double)pesoFondo * pesoFrente * diferencia * diferencia;

            if (varianza <= mejorVarianza) continue;
            mejorVarianza = varianza;
            mejorUmbral = (byte)t;
        }

        return mejorUmbral;
    }

    // ---------------------------------------------------------------------------------
    /// <summary>
    /// Estima la inclinacion por perfil de proyeccion: se prueban angulos y se elige el
    /// que produce el perfil horizontal mas "contrastado". Cuando el texto esta recto,
    /// las lineas de texto y los espacios entre ellas quedan alineados y la varianza de
    /// la suma por filas se dispara.
    ///
    /// El analisis se hace sobre una copia reducida: el angulo no necesita la resolucion
    /// completa y a 300 DPI la busqueda seria innecesariamente lenta.
    /// </summary>
    internal static double EstimarInclinacion(byte[] grises, int ancho, int alto, double maximoGrados)
    {
        if (maximoGrados <= 0) return 0.0;

        var (mini, miniAncho, miniAlto) = Reducir(grises, ancho, alto, AnchoAnalisis);

        // Binarizacion previa solo para medir: el perfil de proyeccion necesita tinta o nada.
        var umbral = UmbralOtsu(mini);
        var tinta = new byte[mini.Length];
        for (var i = 0; i < mini.Length; i++) tinta[i] = mini[i] > umbral ? (byte)0 : (byte)1;

        var mejorAngulo = 0.0;
        var mejorPuntuacion = PuntuacionProyeccion(tinta, miniAncho, miniAlto, 0.0);

        for (var angulo = -maximoGrados; angulo <= maximoGrados; angulo += PasoAngulo)
        {
            if (Math.Abs(angulo) < 1e-9) continue;

            var puntuacion = PuntuacionProyeccion(tinta, miniAncho, miniAlto, angulo);
            if (puntuacion <= mejorPuntuacion) continue;

            mejorPuntuacion = puntuacion;
            mejorAngulo = angulo;
        }

        return mejorAngulo;
    }

    /// <summary>
    /// Varianza de la suma de tinta por fila tras inclinar. No se rota la imagen: basta
    /// con desplazar cada columna, que es una cizalladura y aproxima la rotacion para
    /// angulos pequenos con una fraccion del coste.
    /// </summary>
    private static double PuntuacionProyeccion(byte[] tinta, int ancho, int alto, double anguloGrados)
    {
        var tangente = Math.Tan(anguloGrados * Math.PI / 180.0);
        var filas = new int[alto];

        for (var x = 0; x < ancho; x++)
        {
            var desplazamiento = (int)Math.Round((x - (ancho / 2.0)) * tangente);

            for (var y = 0; y < alto; y++)
            {
                var origenY = y + desplazamiento;
                if (origenY < 0 || origenY >= alto) continue;
                filas[y] += tinta[(origenY * ancho) + x];
            }
        }

        double media = 0;
        foreach (var f in filas) media += f;
        media /= alto;

        double varianza = 0;
        foreach (var f in filas)
        {
            var d = f - media;
            varianza += d * d;
        }

        return varianza / alto;
    }

    /// <summary>Rotacion bilineal alrededor del centro, conservando el tamano.</summary>
    internal static byte[] Rotar(byte[] grises, int ancho, int alto, double anguloGrados)
    {
        var radianes = anguloGrados * Math.PI / 180.0;
        var cos = Math.Cos(radianes);
        var sen = Math.Sin(radianes);
        var cx = ancho / 2.0;
        var cy = alto / 2.0;

        var destino = new byte[grises.Length];

        for (var y = 0; y < alto; y++)
        {
            for (var x = 0; x < ancho; x++)
            {
                var dx = x - cx;
                var dy = y - cy;

                var ox = (dx * cos) + (dy * sen) + cx;
                var oy = (-dx * sen) + (dy * cos) + cy;

                var x0 = (int)Math.Floor(ox);
                var y0 = (int)Math.Floor(oy);

                if (x0 < 0 || y0 < 0 || x0 + 1 >= ancho || y0 + 1 >= alto)
                {
                    destino[(y * ancho) + x] = 255;   // fondo blanco fuera de la imagen
                    continue;
                }

                var fx = ox - x0;
                var fy = oy - y0;

                var p00 = grises[(y0 * ancho) + x0];
                var p10 = grises[(y0 * ancho) + x0 + 1];
                var p01 = grises[((y0 + 1) * ancho) + x0];
                var p11 = grises[((y0 + 1) * ancho) + x0 + 1];

                var superior = (p00 * (1 - fx)) + (p10 * fx);
                var inferior = (p01 * (1 - fx)) + (p11 * fx);

                destino[(y * ancho) + x] = (byte)Math.Clamp((superior * (1 - fy)) + (inferior * fy), 0, 255);
            }
        }

        return destino;
    }

    /// <summary>Reduccion por muestreo de vecino mas cercano. Solo se usa para medir el angulo.</summary>
    private static (byte[] Pixeles, int Ancho, int Alto) Reducir(byte[] grises, int ancho, int alto, int anchoDestino)
    {
        if (ancho <= anchoDestino) return (grises, ancho, alto);

        var escala = ancho / (double)anchoDestino;
        var altoDestino = Math.Max(1, (int)(alto / escala));
        var destino = new byte[anchoDestino * altoDestino];

        for (var y = 0; y < altoDestino; y++)
        {
            var oy = Math.Min(alto - 1, (int)(y * escala));
            for (var x = 0; x < anchoDestino; x++)
            {
                var ox = Math.Min(ancho - 1, (int)(x * escala));
                destino[(y * anchoDestino) + x] = grises[(oy * ancho) + ox];
            }
        }

        return (destino, anchoDestino, altoDestino);
    }
}
