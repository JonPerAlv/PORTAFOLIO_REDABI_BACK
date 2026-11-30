using System.Text.RegularExpressions;
using Redabi.Curp.Modelo;

namespace Redabi.Curp.Validacion;

/// <summary>
/// Forma y desglose posicional de la CURP.
///
///   1-4    iniciales (1a letra y 1a vocal interna del paterno, 1a del materno, 1a del nombre)
///   5-10   fecha de nacimiento AAMMDD
///   11     sexo H o M
///   12-13  entidad federativa (NE si nacio en el extranjero)
///   14-16  primeras consonantes internas de paterno, materno y nombre
///   17     homoclave: digito si nacio antes del 2000, letra si es del 2000 en adelante
///   18     digito verificador
/// </summary>
public static class CurpEstructura
{
    private static readonly TimeSpan TimeoutRegex = TimeSpan.FromSeconds(1);

    /// <summary>Forma completa, anclada. El texto se pasa ya en mayusculas.</summary>
    public static readonly Regex Forma = new(
        @"^[A-Z][AEIOUX][A-Z]{2}\d{6}[HM][A-Z]{2}[B-DF-HJ-NP-TV-Z]{3}[A-Z\d]\d$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant,
        TimeoutRegex);

    /// <summary>
    /// La misma forma sin anclar, para localizar CURPs dentro de un texto libre o del
    /// payload de un QR. Las guardas laterales evitan cortar una cadena mas larga por
    /// la mitad y dar por buena una subcadena de 18 caracteres.
    /// </summary>
    public static readonly Regex Buscador = new(
        @"(?<![A-Z0-9])[A-Z][AEIOUX][A-Z]{2}\d{6}[HM][A-Z]{2}[B-DF-HJ-NP-TV-Z]{3}[A-Z\d]\d(?![A-Z0-9])",
        RegexOptions.Compiled | RegexOptions.CultureInvariant,
        TimeoutRegex);

    /// <summary>Posiciones 0-indexadas que en una CURP bien formada solo admiten digito.</summary>
    public static bool PosicionEsDigito(int indice0) => indice0 is >= 4 and <= 9 || indice0 == 17;

    /// <summary>Posiciones 0-indexadas que solo admiten letra. La 16 (homoclave) admite ambas.</summary>
    public static bool PosicionEsLetra(int indice0) => indice0 is <= 3 or (>= 10 and <= 15);

    /// <summary>Mayusculas invariantes, sin espacios ni guiones. No toca acentos ni enes.</summary>
    public static string Normalizar(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return string.Empty;

        Span<char> buffer = stackalloc char[texto!.Length];
        var n = 0;
        foreach (var c in texto)
        {
            if (char.IsWhiteSpace(c) || c == '-' || c == '_') continue;
            buffer[n++] = char.ToUpperInvariant(c);
        }
        return new string(buffer[..n]);
    }

    public static bool FormaValida(string? curp)
    {
        if (string.IsNullOrEmpty(curp) || curp!.Length != 18) return false;
        try { return Forma.IsMatch(curp); }
        catch (RegexMatchTimeoutException) { return false; }
    }

    /// <summary>Todas las CURPs con forma valida presentes en un texto, en orden de aparicion y sin repetir.</summary>
    public static IReadOnlyList<string> Buscar(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return Array.Empty<string>();

        var enMayusculas = texto!.ToUpperInvariant();
        var encontradas = new List<string>();
        var vistas = new HashSet<string>(StringComparer.Ordinal);

        try
        {
            foreach (Match m in Buscador.Matches(enMayusculas))
            {
                if (vistas.Add(m.Value)) encontradas.Add(m.Value);
            }
        }
        catch (RegexMatchTimeoutException)
        {
            return encontradas;
        }

        return encontradas;
    }

    /// <summary>
    /// Desglosa una CURP de 18 caracteres. Devuelve null si la forma no es valida.
    /// FechaNacimiento queda a null si la fecha codificada no existe (p.ej. 31 de febrero).
    /// </summary>
    public static CurpDesglose? Desglosar(string? curp)
    {
        if (!FormaValida(curp)) return null;

        var c = curp!;
        var homoclave = c[16];
        var sigloBase = char.IsDigit(homoclave) ? 1900 : 2000;

        return new CurpDesglose
        {
            Curp = c,
            Iniciales = c.Substring(0, 4),
            FechaAaMmDd = c.Substring(4, 6),
            Sexo = c[10],
            Entidad = c.Substring(11, 2),
            Consonantes = c.Substring(13, 3),
            Homoclave = homoclave,
            DigitoVerificador = c[17],
            SigloBase = sigloBase,
            FechaNacimiento = AFecha(c.Substring(4, 6), sigloBase),
        };
    }

    /// <summary>Convierte AAMMDD + siglo en una fecha real. Null si el dia no existe en ese mes.</summary>
    public static DateTime? AFecha(string aammdd, int sigloBase)
    {
        if (aammdd.Length != 6) return null;
        if (!int.TryParse(aammdd.AsSpan(0, 2), out var aa)) return null;
        if (!int.TryParse(aammdd.AsSpan(2, 2), out var mm)) return null;
        if (!int.TryParse(aammdd.AsSpan(4, 2), out var dd)) return null;

        if (mm is < 1 or > 12) return null;
        var anio = sigloBase + aa;
        if (dd < 1 || dd > DateTime.DaysInMonth(anio, mm)) return null;

        return new DateTime(anio, mm, dd);
    }

    /// <summary>AAMMDD tal como lo codificaria la CURP para esa fecha.</summary>
    public static string ADigitosFecha(DateTime fecha)
        => $"{fecha.Year % 100:00}{fecha.Month:00}{fecha.Day:00}";
}
