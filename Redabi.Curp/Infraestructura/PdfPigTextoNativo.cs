using System.Text;
using Redabi.Curp.Contratos;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace Redabi.Curp.Infraestructura;

/// <summary>
/// Capa de texto nativa con PdfPig. Apache 2.0, cien por cien gestionado, sin binarios
/// nativos: es la unica pieza de la cascada que no depende de nada externo.
///
/// Muchos PDF "escaneados" en realidad traen texto (los emitidos por RENAPO desde su
/// portal, por ejemplo). Comprobarlo antes de rasterizar ahorra el OCR entero.
///
/// El texto se reconstruye por lineas a partir de las palabras y sus coordenadas, no
/// con Page.Text: esa propiedad devuelve todo concatenado sin saltos, y la estructura
/// por lineas es justo lo que ExtractorCamposImpresos necesita para separar una
/// etiqueta de la siguiente.
/// </summary>
public sealed class PdfPigTextoNativo : IPdfTextoNativo
{
    /// <summary>
    /// Minimo de caracteres para considerar que hay capa de texto aprovechable. Por
    /// debajo de esto suele ser un escaneo con una marca de agua o un pie de pagina
    /// vectorial, y conviene ir al OCR.
    /// </summary>
    private const int MinimoCaracteresUtiles = 40;

    /// <summary>Tolerancia vertical, en puntos, para agrupar palabras en la misma linea.</summary>
    private const double ToleranciaLinea = 3.0;

    public Task<string?> ExtraerAsync(Stream pdf, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        using var documento = Abrir(pdf);
        var sb = new StringBuilder();

        foreach (var pagina in documento.GetPages())
        {
            ct.ThrowIfCancellationRequested();
            sb.AppendLine(TextoDePagina(pagina));
        }

        var texto = sb.ToString();
        var utiles = texto.Count(char.IsLetterOrDigit);

        return Task.FromResult(utiles >= MinimoCaracteresUtiles ? texto : null);
    }

    public Task<int> ContarPaginasAsync(Stream pdf, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        using var documento = Abrir(pdf);
        return Task.FromResult(documento.NumberOfPages);
    }

    private static PdfDocument Abrir(Stream pdf)
    {
        if (pdf.CanSeek) pdf.Position = 0;

        try
        {
            return PdfDocument.Open(pdf, new ParsingOptions { UseLenientParsing = true });
        }
        catch (Exception ex) when (EsCifrado(ex))
        {
            throw new EntradaInvalidaException(
                MotivoEntradaInvalida.Cifrado,
                "El PDF esta protegido con contrasena y no se puede procesar.");
        }
    }

    /// <summary>
    /// PdfPig ha movido de namespace su excepcion de cifrado entre versiones menores,
    /// asi que se identifica por nombre de tipo en lugar de por catch tipado. Es feo,
    /// pero es preferible a que una actualizacion de parche convierta un PDF protegido
    /// en un error 500 sin diagnostico.
    /// </summary>
    private static bool EsCifrado(Exception ex)
        => ex.GetType().Name.Contains("Encrypted", StringComparison.OrdinalIgnoreCase)
           || ex.Message.Contains("password", StringComparison.OrdinalIgnoreCase)
           || ex.Message.Contains("encrypted", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Reconstruye las lineas agrupando palabras por su coordenada vertical.
    /// En PDF el origen esta abajo a la izquierda, asi que las lineas van de mayor a
    /// menor Y y las palabras de menor a mayor X.
    /// </summary>
    private static string TextoDePagina(Page pagina)
    {
        var palabras = pagina.GetWords().ToList();
        if (palabras.Count == 0) return pagina.Text ?? string.Empty;

        var lineas = new List<(double Y, List<Word> Palabras)>();

        foreach (var palabra in palabras.OrderByDescending(p => p.BoundingBox.Bottom))
        {
            var y = palabra.BoundingBox.Bottom;
            var linea = lineas.FirstOrDefault(l => Math.Abs(l.Y - y) <= ToleranciaLinea);

            if (linea.Palabras is null)
            {
                lineas.Add((y, new List<Word> { palabra }));
            }
            else
            {
                linea.Palabras.Add(palabra);
            }
        }

        var sb = new StringBuilder();
        foreach (var (_, enLinea) in lineas)
        {
            var texto = string.Join(" ", enLinea.OrderBy(p => p.BoundingBox.Left).Select(p => p.Text));
            if (!string.IsNullOrWhiteSpace(texto)) sb.AppendLine(texto);
        }

        return sb.ToString();
    }
}
