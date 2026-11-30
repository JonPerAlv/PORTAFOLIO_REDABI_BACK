using Redabi.Curp.Contratos;
using SkiaSharp;
using ZXingCpp;

namespace Redabi.Curp.Infraestructura;

/// <summary>
/// Decodificacion de QR con zxing-cpp (Apache 2.0) a traves de sus bindings gestionados.
///
/// Alternativa a <see cref="ZXingLectorQr"/>, que usa ZXing.Net. Los dos leen el mismo
/// formato; la diferencia esta en los codigos degradados, donde zxing-cpp es
/// sensiblemente mejor porque es el motor mantenido y ZXing.Net es un port del ZXing de
/// Java de hace anos.
///
/// Coste: arrastra una biblioteca nativa (ZXing.dll en win-x64). Va DENTRO del paquete
/// NuGet, igual que PDFium, asi que no hay que instalar nada en el servidor, pero deja de
/// ser codigo 100 % gestionado.
///
/// Como el otro lector, se le pasa la imagen SIN binarizar: hace su propia binarizacion.
/// </summary>
public sealed class ZXingCppLectorQr : ILectorQr
{
    private static readonly ReaderOptions Opciones = new()
    {
        Formats = BarcodeFormat.QRCode,
        TryHarder = true,
        TryRotate = true,
        TryInvert = true,
    };

    /// <summary>
    /// Pixeles por encima de los cuales no se intenta el realce. Una pagina carta a 150
    /// DPI ronda los 2,1 millones y entra; a 300 DPI son 8,4 millones y queda fuera.
    /// </summary>
    internal const int PixelesMaximosParaRealzar = 3_000_000;

    public IReadOnlyList<CodigoLeido> Decodificar(ImagenPagina imagen, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        using var bitmap = SKBitmap.Decode(imagen.Png);
        if (bitmap is null) return Array.Empty<CodigoLeido>();

        var grises = SkiaPreprocesador.AEscalaDeGrises(bitmap);
        var payloads = Leer(grises, bitmap.Width, bitmap.Height);
        if (payloads.Count > 0) return payloads;

        // --- Realce, solo si la imagen tal cual no ha dado nada -------------------------
        // Medido sobre GAOF690314HTCRVR07, el unico documento del lote que no se lee de
        // ninguna otra forma. Las tres piezas hacen falta y en este orden.
        if ((long)bitmap.Width * bitmap.Height > PixelesMaximosParaRealzar) return payloads;

        ct.ThrowIfCancellationRequested();

        Autocontraste(grises);
        var (ampliado, ancho, alto) = Duplicar(grises, bitmap.Width, bitmap.Height);
        Enfocar(ampliado, ancho, alto);

        return Leer(ampliado, ancho, alto);
    }

    private static IReadOnlyList<CodigoLeido> Leer(byte[] grises, int ancho, int alto)
    {
        var vista = new ImageView(grises, ancho, alto, ImageFormat.Lum);

        var codigos = new List<CodigoLeido>();
        var vistos = new HashSet<string>(StringComparer.Ordinal);

        // Puede haber mas de un codigo en la pagina; se devuelven todos y ya filtrara por
        // patron quien llame.
        foreach (var resultado in BarcodeReader.Read(vista, Opciones))
        {
            if (string.IsNullOrWhiteSpace(resultado.Text)) continue;
            if (!vistos.Add(resultado.Text)) continue;

            codigos.Add(new CodigoLeido(resultado.Text, Rotacion(resultado), Caja(resultado)));
        }

        return codigos;
    }

    /// <summary>
    /// Giro del simbolo, en grados horarios, sacado de la inclinacion de su borde superior.
    ///
    /// Se calcula aqui en vez de usar Barcode.Orientation para no depender de la convencion
    /// de signo de la libreria, que no esta documentada en el binding: el eje Y de una imagen
    /// crece hacia ABAJO, asi que un atan2 sobre las esquinas da directamente el sentido
    /// horario, que es el que espera <see cref="CodigoLeido.RotacionGrados"/>.
    ///
    /// El realce duplica el tamano de la imagen antes de releer, pero eso no afecta: escalar
    /// las dos coordenadas por igual no cambia el angulo.
    /// </summary>
    private static double? Rotacion(Barcode resultado)
    {
        var posicion = resultado.Position;

        var dx = posicion.TopRight.X - posicion.TopLeft.X;
        var dy = posicion.TopRight.Y - posicion.TopLeft.Y;

        // Un simbolo degenerado (esquinas coincidentes) no dice nada del giro, y devolver 0
        // seria afirmar que esta derecho.
        if (dx == 0 && dy == 0) return null;

        return Math.Atan2(dy, dx) * 180.0 / Math.PI;
    }

    /// <summary>
    /// Rectangulo que envuelve al simbolo. Es la caja alineada con los ejes, no el
    /// cuadrilatero exacto: para lo que se usa —anclar y dar escala— sobra, y evita arrastrar
    /// cuatro puntos por todo el modulo.
    /// </summary>
    private static CajaCodigo? Caja(Barcode resultado)
    {
        var p = resultado.Position;

        var xs = new[] { p.TopLeft.X, p.TopRight.X, p.BottomRight.X, p.BottomLeft.X };
        var ys = new[] { p.TopLeft.Y, p.TopRight.Y, p.BottomRight.Y, p.BottomLeft.Y };

        var caja = new CajaCodigo(xs.Min(), ys.Min(), xs.Max(), ys.Max());

        return caja.Ancho > 0 && caja.Alto > 0 ? caja : null;
    }

    /// <summary>
    /// Estira el rango de grises a 0-255. Sin recorte de percentiles: en un QR los
    /// extremos son la tinta y el papel, no valores atipicos que convenga descartar.
    /// </summary>
    internal static void Autocontraste(byte[] grises)
    {
        if (grises.Length == 0) return;

        byte minimo = 255, maximo = 0;
        foreach (var v in grises)
        {
            if (v < minimo) minimo = v;
            if (v > maximo) maximo = v;
        }

        if (maximo <= minimo) return;   // imagen plana: no hay nada que estirar

        var rango = maximo - minimo;
        for (var i = 0; i < grises.Length; i++)
        {
            grises[i] = (byte)(((grises[i] - minimo) * 255) / rango);
        }
    }

    /// <summary>
    /// Duplica el tamano con remuestreo bicubico de Catmull-Rom.
    ///
    /// El interpolador NO es intercambiable, es la pieza de la que depende que esto
    /// funcione. Medido sobre GAOF690314HTCRVR07, con el mismo autocontraste y el mismo
    /// enfoque detras: Catmull-Rom y Lanczos lo decodifican; bilineal NO, y el cubico de
    /// Skia (Mitchell, SKFilterQuality.High) TAMPOCO. Los dos suavizan de mas el borde
    /// entre modulos y el enfoque posterior ya no lo recupera. Cambiar esto por
    /// SKBitmap.Resize porque es mas corto deshace el arreglo entero sin que ninguna
    /// prueba lo delate de forma evidente.
    /// </summary>
    internal static (byte[] Grises, int Ancho, int Alto) Duplicar(byte[] grises, int ancho, int alto)
    {
        if (ancho <= 1 || alto <= 1) return (grises, ancho, alto);

        var ancho2 = ancho * 2;
        var alto2 = alto * 2;

        var horizontal = new double[ancho2 * alto];
        for (var y = 0; y < alto; y++)
        {
            for (var x = 0; x < ancho2; x++)
            {
                var origen = ((x + 0.5) / 2.0) - 0.5;
                var i0 = (int)Math.Floor(origen);
                double suma = 0, pesos = 0;

                for (var k = -1; k <= 2; k++)
                {
                    var peso = NucleoCatmullRom(origen - (i0 + k));
                    suma += grises[(y * ancho) + Math.Clamp(i0 + k, 0, ancho - 1)] * peso;
                    pesos += peso;
                }

                horizontal[(y * ancho2) + x] = pesos != 0 ? suma / pesos : 0;
            }
        }

        var destino = new byte[ancho2 * alto2];
        for (var x = 0; x < ancho2; x++)
        {
            for (var y = 0; y < alto2; y++)
            {
                var origen = ((y + 0.5) / 2.0) - 0.5;
                var j0 = (int)Math.Floor(origen);
                double suma = 0, pesos = 0;

                for (var k = -1; k <= 2; k++)
                {
                    var peso = NucleoCatmullRom(origen - (j0 + k));
                    suma += horizontal[(Math.Clamp(j0 + k, 0, alto - 1) * ancho2) + x] * peso;
                    pesos += peso;
                }

                destino[(y * ancho2) + x] = (byte)Math.Clamp(pesos != 0 ? suma / pesos : 0, 0, 255);
            }
        }

        return (destino, ancho2, alto2);
    }

    /// <summary>Nucleo bicubico de Catmull-Rom (a = -0.5), soporte de 4 muestras.</summary>
    private static double NucleoCatmullRom(double distancia)
    {
        var x = Math.Abs(distancia);
        const double a = -0.5;

        if (x <= 1) return ((a + 2) * x * x * x) - ((a + 3) * x * x) + 1;
        if (x < 2) return (a * x * x * x) - (5 * a * x * x) + (8 * a * x) - (4 * a);
        return 0;
    }

    /// <summary>
    /// Mascara de enfoque: original + (original - desenfocado), con desenfoque de caja de
    /// radio 2. Devuelve el borde entre modulos que la interpolacion suaviza.
    /// </summary>
    internal static void Enfocar(byte[] grises, int ancho, int alto)
    {
        if (ancho < 5 || alto < 5) return;

        var desenfocado = DesenfoqueCaja(grises, ancho, alto, radio: 2);

        for (var i = 0; i < grises.Length; i++)
        {
            grises[i] = (byte)Math.Clamp(grises[i] + (grises[i] - desenfocado[i]), 0, 255);
        }
    }

    /// <summary>Desenfoque de caja separable: dos pasadas de una dimension, no una ventana 2D.</summary>
    private static byte[] DesenfoqueCaja(byte[] grises, int ancho, int alto, int radio)
    {
        var intermedio = new byte[grises.Length];
        var ventana = (radio * 2) + 1;

        for (var y = 0; y < alto; y++)
        {
            var fila = y * ancho;
            for (var x = 0; x < ancho; x++)
            {
                var suma = 0;
                for (var d = -radio; d <= radio; d++)
                {
                    suma += grises[fila + Math.Clamp(x + d, 0, ancho - 1)];
                }

                intermedio[fila + x] = (byte)(suma / ventana);
            }
        }

        var destino = new byte[grises.Length];
        for (var x = 0; x < ancho; x++)
        {
            for (var y = 0; y < alto; y++)
            {
                var suma = 0;
                for (var d = -radio; d <= radio; d++)
                {
                    suma += intermedio[(Math.Clamp(y + d, 0, alto - 1) * ancho) + x];
                }

                destino[(y * ancho) + x] = (byte)(suma / ventana);
            }
        }

        return destino;
    }
}
