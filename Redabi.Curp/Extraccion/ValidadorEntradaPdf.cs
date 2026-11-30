using Redabi.Curp.Contratos;
using Redabi.Curp.Modelo;

namespace Redabi.Curp.Extraccion;

/// <summary>
/// Validacion del archivo de entrada ANTES de procesar su contenido.
///
/// El archivo lo sube un usuario, asi que se comprueba lo barato primero y se rechaza
/// cuanto antes: tamano, firma real de PDF, numero de paginas y cifrado. El numero de
/// paginas se cuenta con PdfPig, sin rasterizar nada.
///
/// Lo que esto NO es: un aislamiento real. Aislar de verdad significa un proceso o un
/// contenedor aparte por documento. Estas comprobaciones cubren el vector realista
/// (PDF gigante, bomba de descompresion, agotamiento de CPU) y son proporcionadas a un
/// piloto. Si el modulo llega a recibir subidas desde internet abierto, el siguiente
/// paso es ejecutar detras de ICurpDocumentReader un worker en proceso separado.
/// </summary>
public sealed class ValidadorEntradaPdf
{
    private static readonly byte[] FirmaPdf = { 0x25, 0x50, 0x44, 0x46, 0x2D }; // "%PDF-"

    private readonly IPdfTextoNativo _texto;

    public ValidadorEntradaPdf(IPdfTextoNativo texto) => _texto = texto;

    /// <summary>
    /// Lee el stream de forma acotada y valida el contenido.
    /// Devuelve los bytes para que el resto de la cascada los reutilice sin volver a leer.
    /// </summary>
    public async Task<byte[]> ValidarYLeerAsync(Stream pdf, EntradaOpciones opciones, CancellationToken ct = default)
    {
        if (pdf is null) throw new ArgumentNullException(nameof(pdf));

        var bytes = await LeerAcotadoAsync(pdf, opciones.TamanoMaximoBytes, ct).ConfigureAwait(false);

        if (bytes.Length == 0)
            throw new EntradaInvalidaException(MotivoEntradaInvalida.Vacio, "El archivo esta vacio.");

        // Firma real, no la extension ni el Content-Type: los dos los controla quien sube.
        if (!EmpiezaPorFirmaPdf(bytes))
            throw new EntradaInvalidaException(
                MotivoEntradaInvalida.NoEsPdf,
                "El archivo no es un PDF: no empieza por la firma %PDF-.");

        int paginas;
        using (var ms = new MemoryStream(bytes, writable: false))
        {
            try
            {
                paginas = await _texto.ContarPaginasAsync(ms, ct).ConfigureAwait(false);
            }
            catch (EntradaInvalidaException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new EntradaInvalidaException(
                    MotivoEntradaInvalida.Corrupto,
                    "El PDF no se pudo abrir: " + ex.Message);
            }
        }

        if (paginas <= 0)
            throw new EntradaInvalidaException(MotivoEntradaInvalida.Corrupto, "El PDF no declara ninguna pagina.");

        if (paginas > opciones.PaginasMaximas)
            throw new EntradaInvalidaException(
                MotivoEntradaInvalida.DemasiadasPaginas,
                $"El PDF tiene {paginas} paginas y el maximo admitido es {opciones.PaginasMaximas}. " +
                "Una constancia de CURP es de una sola pagina.");

        return bytes;
    }

    private static bool EmpiezaPorFirmaPdf(byte[] bytes)
    {
        // Algunos generadores meten basura antes de la cabecera; la especificacion tolera
        // hasta 1024 bytes de desplazamiento, asi que se busca en ese margen.
        var limite = Math.Min(bytes.Length - FirmaPdf.Length, 1024);
        for (var offset = 0; offset <= limite; offset++)
        {
            var coincide = true;
            for (var i = 0; i < FirmaPdf.Length; i++)
            {
                if (bytes[offset + i] == FirmaPdf[i]) continue;
                coincide = false;
                break;
            }
            if (coincide) return true;
        }
        return false;
    }

    /// <summary>
    /// Lee como mucho <paramref name="maximo"/> bytes y lanza si hay mas.
    ///
    /// El tope se aplica leyendo, no consultando Stream.Length: un stream de red no
    /// tiene Length fiable, y comprobar el Content-Length declarado no impide que
    /// lleguen mas bytes de los anunciados.
    /// </summary>
    internal static async Task<byte[]> LeerAcotadoAsync(Stream origen, long maximo, CancellationToken ct)
    {
        using var destino = new MemoryStream();
        var buffer = new byte[81920];
        long total = 0;

        while (true)
        {
            ct.ThrowIfCancellationRequested();

            var leidos = await origen.ReadAsync(buffer, 0, buffer.Length, ct).ConfigureAwait(false);
            if (leidos == 0) break;

            total += leidos;
            if (total > maximo)
            {
                throw new EntradaInvalidaException(
                    MotivoEntradaInvalida.DemasiadoGrande,
                    $"El archivo supera el maximo de {maximo / 1024 / 1024} MB.");
            }

            destino.Write(buffer, 0, leidos);
        }

        return destino.ToArray();
    }
}
