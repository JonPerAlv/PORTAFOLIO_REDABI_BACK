namespace Redabi.Curp.Extraccion;

/// <summary>
/// Lectura del codigo QR del reverso de la credencial para votar.
///
/// El reverso trae CUATRO simbolos y solo uno sirve:
///
///   - Dos QR grandes con datos binarios cifrados (858 bytes cada uno en la credencial
///     medida). Decodifican como simbolo pero no a texto util: son de uso interno del INE
///     y no hay especificacion publica. Fuera de alcance.
///   - Un codigo de barras lineal arriba a la izquierda, que no decodifica a ninguna
///     escala con los lectores disponibles. Tambien fuera de alcance.
///   - Un QR pequeno con una URL EN TEXTO PLANO. Este es el que se usa.
///
/// El payload es de la forma:
///
///     http://qr.ine.mx/462012659657901269480503/20241023/P/006069
///                      |___________|__|_______| |______| | |____|
///                       OCR (13)   (2) CIC (9)   emision  tipo folio
///
/// POR QUE ESTA RUTA IMPORTA MAS QUE EL OCR. Un QR lleva correccion de errores
/// Reed-Solomon: o decodifica exacto, o no decodifica. No hay lectura "casi bien" como en
/// el OCR. Medido sobre el escaneo de referencia, este QR decodifica a la resolucion
/// NATIVA de 150 DPI, sobre la pagina completa y sin recortar ni reescalar nada. Es decir:
/// el numero de identificacion, que es el dato que se pide, sale sin depender del OCR.
/// </summary>
public static class CamposDesdeQrIne
{
    /// <summary>Host del QR de texto plano. Lo que no venga de aqui no es de una credencial.</summary>
    private const string Host = "qr.ine.mx";

    /// <summary>13 del OCR + 2 de relleno + 9 del CIC.</summary>
    private const int LongitudBloqueIdentificadores = 24;

    /// <summary>
    /// Interpreta un payload de QR. Devuelve false, sin lanzar, ante cualquier cosa que no
    /// encaje: en una pagina con cuatro simbolos lo normal es que a este metodo lleguen
    /// tambien los binarios de los QR cifrados.
    /// </summary>
    public static bool TryLeer(string? payload, out DatosQrIne datos)
    {
        datos = new DatosQrIne();

        if (string.IsNullOrWhiteSpace(payload)) return false;
        if (payload!.IndexOf(Host, StringComparison.OrdinalIgnoreCase) < 0) return false;

        if (!Uri.TryCreate(payload.Trim(), UriKind.Absolute, out var uri)) return false;
        if (!uri.Host.Equals(Host, StringComparison.OrdinalIgnoreCase)) return false;

        var partes = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (partes.Length == 0) return false;

        var identificadores = partes[0];
        if (identificadores.Length != LongitudBloqueIdentificadores) return false;
        if (!identificadores.All(char.IsDigit)) return false;

        // Se toman los extremos y se ignoran los dos digitos de en medio. Solo se ha visto
        // "01" ahi, pero es la parte del formato de la que menos se sabe y no hace falta
        // para nada: anclarse a un valor concreto seria fragil sin ganar nada.
        datos = new DatosQrIne
        {
            Numero = identificadores.Substring(0, 13),
            Cic = identificadores.Substring(15, 9),
            FechaEmision = AFecha(partes.Length > 1 ? partes[1] : null),
            Tipo = partes.Length > 2 ? partes[2] : null,
            Folio = partes.Length > 3 ? partes[3] : null,
        };

        return true;
    }

    /// <summary>Convierte AAAAMMDD. Devuelve null ante cualquier cosa que no sea una fecha real.</summary>
    private static DateTime? AFecha(string? aaaammdd)
    {
        if (string.IsNullOrEmpty(aaaammdd) || aaaammdd!.Length != 8) return null;
        if (!aaaammdd.All(char.IsDigit)) return null;

        return DateTime.TryParseExact(
            aaaammdd, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out var fecha)
            ? fecha
            : null;
    }
}

/// <summary>Lo que aporta el QR de texto plano del reverso.</summary>
public sealed class DatosQrIne
{
    /// <summary>Los 13 digitos que identifican la credencial. El dato que se busca.</summary>
    public string? Numero { get; init; }

    /// <summary>Codigo de identificacion de la credencial, 9 digitos.</summary>
    public string? Cic { get; init; }

    public DateTime? FechaEmision { get; init; }

    /// <summary>Una letra. En la credencial medida, "P". No se interpreta.</summary>
    public string? Tipo { get; init; }

    /// <summary>Folio impreso junto a la firma del reverso.</summary>
    public string? Folio { get; init; }
}
