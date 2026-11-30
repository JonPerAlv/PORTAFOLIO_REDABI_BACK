using System.Collections.Concurrent;
using System.Text;
using Redabi.Curp.Contratos;
using Redabi.Curp.Modelo;
using Tesseract;

namespace Redabi.Curp.Infraestructura;

/// <summary>
/// OCR con Tesseract (Apache 2.0). Corre en local, sin ningun servicio en la nube.
/// Implementa un pool de instancias de TesseractEngine reutilizables entre hilos
/// para eliminar el costo de ~100 ms por carga de traineddata en cada documento.
/// </summary>
public sealed class TesseractOcrEngine : IOcrEngine, IDisposable
{
    private readonly OcrOpciones _opciones;
    private readonly ConcurrentDictionary<string, ConcurrentBag<TesseractEngine>> _motoresPorIdioma = new();
    private bool _disposed;

    public TesseractOcrEngine(OcrOpciones opciones)
    {
        _opciones = opciones ?? throw new ArgumentNullException(nameof(opciones));

        if (!Directory.Exists(_opciones.RutaTessdata))
        {
            throw new DirectoryNotFoundException(
                $"No existe la carpeta de datos de Tesseract: '{Path.GetFullPath(_opciones.RutaTessdata)}'. " +
                "Descarga spa.traineddata y osd.traineddata y apunta Curp:Ocr:RutaTessdata a su carpeta. " +
                "Ver el apartado de requisitos externos del README.");
        }
    }

    public Task<OcrResultado> ReconocerAsync(
        ImagenPagina imagen, OcrPeticion peticion, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (_disposed) throw new ObjectDisposedException(nameof(TesseractOcrEngine));

        var bolsa = _motoresPorIdioma.GetOrAdd(peticion.Idioma, _ => new ConcurrentBag<TesseractEngine>());
        if (!bolsa.TryTake(out var motor))
        {
            motor = new TesseractEngine(_opciones.RutaTessdata, peticion.Idioma, EngineMode.Default);
        }

        try
        {
            if (!string.IsNullOrEmpty(peticion.ListaBlancaCaracteres))
            {
                motor.SetVariable("tessedit_char_whitelist", peticion.ListaBlancaCaracteres);
            }
            else
            {
                motor.SetVariable("tessedit_char_whitelist", "");
            }

            using var pix = Pix.LoadFromMemory(imagen.Png);
            using var pagina = motor.Process(pix, ATesseract(peticion.Segmentacion));

            var texto = pagina.GetText() ?? string.Empty;
            var confianza = pagina.GetMeanConfidence();   // 0.0 - 1.0

            if (!string.IsNullOrEmpty(peticion.ListaBlancaCaracteres))
            {
                texto = FiltrarPorListaBlanca(texto, peticion.ListaBlancaCaracteres!);
            }

            ct.ThrowIfCancellationRequested();
            return Task.FromResult(new OcrResultado(texto, confianza));
        }
        finally
        {
            if (!_disposed)
            {
                bolsa.Add(motor);
            }
            else
            {
                motor.Dispose();
            }
        }
    }

    /// <summary>
    /// Traduce el modo de segmentacion propio al de Tesseract. La traduccion vive aqui,
    /// que es el unico sitio del modulo que tiene derecho a conocer el tipo de la libreria.
    /// </summary>
    private static PageSegMode ATesseract(ModoSegmentacion modo) => modo switch
    {
        ModoSegmentacion.BloqueUnico => PageSegMode.SingleBlock,
        ModoSegmentacion.TextoDisperso => PageSegMode.SparseText,
        _ => PageSegMode.Auto,
    };

    /// <summary>
    /// Deja solo los caracteres admitidos, conservando espacios y saltos de linea para
    /// no destruir la estructura del documento.
    /// </summary>
    internal static string FiltrarPorListaBlanca(string texto, string listaBlanca)
    {
        var admitidos = new HashSet<char>(listaBlanca);
        var sb = new StringBuilder(texto.Length);

        foreach (var c in texto)
        {
            if (c is '\n' or '\r' or ' ' or '\t') sb.Append(c);
            else if (admitidos.Contains(char.ToUpperInvariant(c))) sb.Append(char.ToUpperInvariant(c));
        }

        return sb.ToString();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        foreach (var bolsa in _motoresPorIdioma.Values)
        {
            while (bolsa.TryTake(out var motor))
            {
                motor.Dispose();
            }
        }
        _motoresPorIdioma.Clear();
    }
}
