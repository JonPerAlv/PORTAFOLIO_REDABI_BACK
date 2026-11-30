using Redabi.Curp.Contratos;
using Redabi.Curp.Infraestructura;
using Redabi.Curp.Modelo;
using SkiaSharp;

namespace Redabi.Curp.Extraccion;

/// <summary>
/// Localiza las regiones con contenido dentro de una pagina y las devuelve recortadas.
///
/// POR QUE HACE FALTA. El lector de CURP trabaja sobre constancias que ocupan la hoja
/// entera, asi que le basta con el recorte por fracciones de <see cref="OpcionesPreproceso"/>.
/// Una credencial es otra cosa: es una tarjeta ID-1 (86 x 54 mm) escaneada sobre una hoja
/// carta, o sea alrededor del 8 % del area de la pagina, y el resto es blanco. Recortar
/// "el 30 % inferior de la pagina" no sirve de nada cuando la tarjeta esta arriba a la
/// izquierda y la MRZ ocupa la cuarta parte inferior DE LA TARJETA.
///
/// COMO SE SEPARAN DOS TARJETAS EN LA MISMA HOJA. Por proyeccion: primero se buscan las
/// bandas horizontales que tienen algo de tinta, y dentro de cada banda las columnas que
/// tienen algo de tinta. Eso separa dos tarjetas apiladas o puestas una al lado de la
/// otra, que es como se fotografian el frente y el reverso juntos. NO separa dos tarjetas
/// que se solapen en las dos proyecciones a la vez; para eso haria falta etiquetado de
/// componentes conexas, y no compensa hasta que aparezca un escaneo real que lo pida.
///
/// LIMITE CONOCIDO. Todo esto depende de que el fondo sea claro y uniforme. Una sombra del
/// escaner o un papel amarillento suben el nivel del fondo y hacen que la caja detectada
/// crezca hasta tragarse la pagina entera, con lo que el recorte deja de servir (no rompe
/// nada: devuelve la pagina). Por eso el umbral es configuracion y no una constante.
/// </summary>
internal static class RecorteCredencial
{
    /// <summary>
    /// Devuelve las regiones con contenido, ya recortadas y en PNG, de mayor a menor area.
    ///
    /// Si no encuentra ninguna region utilizable devuelve la lista vacia, no la pagina
    /// entera: quien llama ya probo con la pagina completa antes de recurrir a esto, y
    /// devolversela otra vez solo repetiria el mismo OCR.
    /// </summary>
    public static IReadOnlyList<ImagenPagina> Regiones(ImagenPagina pagina, OcrIneOpciones opciones)
    {
        using var bitmap = SKBitmap.Decode(pagina.Png);
        if (bitmap is null) return Array.Empty<ImagenPagina>();

        var ancho = bitmap.Width;
        var alto = bitmap.Height;
        if (ancho < 2 || alto < 2) return Array.Empty<ImagenPagina>();

        var grises = SkiaPreprocesador.AEscalaDeGrises(bitmap);
        var umbral = (byte)Math.Clamp(opciones.UmbralBlanco, 1, 254);

        var areaMinima = (long)(ancho * (double)alto * Math.Clamp(opciones.FraccionMinimaRegion, 0.0, 1.0));

        var regiones = new List<SKRectI>();

        foreach (var (y0, y1) in RachasConTinta(ProyeccionFilas(grises, ancho, alto, umbral)))
        {
            var columnas = ProyeccionColumnas(grises, ancho, y0, y1, umbral);

            foreach (var (x0, x1) in RachasConTinta(columnas))
            {
                // La banda se recalcula dentro de la region: una fila puede tener tinta por
                // culpa de OTRA tarjeta que este a su lado, y sin esto la region heredaria
                // el alto de la union de las dos.
                var (yy0, yy1) = AjustarVertical(grises, ancho, x0, x1, y0, y1, umbral);
                if (yy1 <= yy0) continue;

                var rect = ConMargen(x0, yy0, x1, yy1, ancho, alto, opciones.MargenRecorte);
                if ((long)rect.Width * rect.Height < areaMinima) continue;

                regiones.Add(rect);
            }
        }

        // Si la unica region detectada es practicamente la pagina entera, el recorte no
        // aporta nada: es el sintoma de un fondo sucio. Se descarta para no pagar un
        // segundo OCR identico al primero.
        if (regiones.Count == 1 && (long)regiones[0].Width * regiones[0].Height > (long)(ancho * alto * 0.9))
            return Array.Empty<ImagenPagina>();

        return regiones
            .OrderByDescending(r => (long)r.Width * r.Height)
            .Select(r => Recortar(pagina, bitmap, r))
            .ToList();
    }

    /// <summary>
    /// Recorta la banda donde deberia estar la MRZ, deducida de la caja del QR.
    ///
    /// <paramref name="escala"/> convierte los pixeles en los que se midio el QR a los de esta
    /// pagina: el QR se lee a la resolucion nativa del escaneo, que es donde decodifica, y el
    /// OCR trabaja a otra mas alta.
    ///
    /// Devuelve null si la banda se sale de la pagina o queda degenerada, que es lo que pasa
    /// cuando la credencial esta girada y la caja del QR ya no significa lo que aqui se supone.
    /// </summary>
    public static ImagenPagina? BandaMrz(
        ImagenPagina pagina, CajaCodigo caja, double escala, BandaMrzOpciones opciones)
    {
        var lado = caja.Lado * escala;
        if (lado <= 0) return null;

        var x0 = (int)Math.Round((caja.X0 * escala) - (opciones.IzquierdaEnLados * lado));
        var x1 = (int)Math.Round((caja.X1 * escala) + (opciones.DerechaEnLados * lado));
        var y0 = (int)Math.Round((caja.Y1 * escala) + (opciones.ArribaEnLados * lado));
        var y1 = (int)Math.Round((caja.Y1 * escala) + (opciones.AbajoEnLados * lado));

        var rect = new SKRectI(
            Math.Max(0, x0), Math.Max(0, y0),
            Math.Min(pagina.Ancho, x1), Math.Min(pagina.Alto, y1));

        // Una banda recortada por el borde de la pagina ya no contiene la MRZ entera, y media
        // MRZ no es una lectura peor: es un bloque que no se reconoce. Mejor no intentarlo y
        // dejar que siga el camino normal.
        if (rect.Width < lado || rect.Height < lado / 2) return null;
        if (x0 < 0 || y1 > pagina.Alto) return null;

        using var bitmap = SKBitmap.Decode(pagina.Png);
        if (bitmap is null) return null;

        return Recortar(pagina, bitmap, rect);
    }

    /// <summary>Para cada fila, si tiene al menos un pixel por debajo del umbral.</summary>
    private static bool[] ProyeccionFilas(byte[] grises, int ancho, int alto, byte umbral)
    {
        var filas = new bool[alto];

        for (var y = 0; y < alto; y++)
        {
            var inicio = y * ancho;
            for (var x = 0; x < ancho; x++)
            {
                if (grises[inicio + x] < umbral)
                {
                    filas[y] = true;
                    break;
                }
            }
        }

        return filas;
    }

    /// <summary>Para cada columna dentro de una banda, si tiene al menos un pixel con tinta.</summary>
    private static bool[] ProyeccionColumnas(byte[] grises, int ancho, int y0, int y1, byte umbral)
    {
        var columnas = new bool[ancho];

        for (var y = y0; y < y1; y++)
        {
            var inicio = y * ancho;
            for (var x = 0; x < ancho; x++)
            {
                if (!columnas[x] && grises[inicio + x] < umbral) columnas[x] = true;
            }
        }

        return columnas;
    }

    /// <summary>
    /// Recorta la banda vertical al contenido real de un rango de columnas concreto.
    /// </summary>
    private static (int Y0, int Y1) AjustarVertical(
        byte[] grises, int ancho, int x0, int x1, int y0, int y1, byte umbral)
    {
        int primera = -1, ultima = -1;

        for (var y = y0; y < y1; y++)
        {
            var inicio = y * ancho;
            for (var x = x0; x < x1; x++)
            {
                if (grises[inicio + x] < umbral)
                {
                    if (primera < 0) primera = y;
                    ultima = y;
                    break;
                }
            }
        }

        return primera < 0 ? (0, 0) : (primera, ultima + 1);
    }

    /// <summary>Rachas consecutivas de true. Devuelve pares [inicio, fin) .</summary>
    private static IEnumerable<(int Desde, int Hasta)> RachasConTinta(bool[] perfil)
    {
        var inicio = -1;

        for (var i = 0; i < perfil.Length; i++)
        {
            if (perfil[i])
            {
                if (inicio < 0) inicio = i;
            }
            else if (inicio >= 0)
            {
                yield return (inicio, i);
                inicio = -1;
            }
        }

        if (inicio >= 0) yield return (inicio, perfil.Length);
    }

    private static SKRectI ConMargen(int x0, int y0, int x1, int y1, int ancho, int alto, int margen)
    {
        margen = Math.Max(0, margen);

        return new SKRectI(
            Math.Max(0, x0 - margen),
            Math.Max(0, y0 - margen),
            Math.Min(ancho, x1 + margen),
            Math.Min(alto, y1 + margen));
    }

    private static ImagenPagina Recortar(ImagenPagina pagina, SKBitmap origen, SKRectI rect)
    {
        using var destino = new SKBitmap(rect.Width, rect.Height, origen.ColorType, origen.AlphaType);
        origen.ExtractSubset(destino, rect);

        return pagina with
        {
            Ancho = rect.Width,
            Alto = rect.Height,
            Png = PdfiumRasterizador.ACodificar(destino, SKEncodedImageFormat.Png, 100),
        };
    }
}
