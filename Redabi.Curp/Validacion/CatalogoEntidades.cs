using System.Globalization;
using System.Text;

namespace Redabi.Curp.Validacion;

/// <summary>
/// Las 32 entidades federativas mas NE (nacido en el extranjero), y el mapeo desde
/// el nombre tal como viene impreso en la constancia.
///
/// El mapeo es una tabla explicita de alias, no un algoritmo de recorte de
/// preposiciones: "CIUDAD DE MEXICO" y "ESTADO DE MEXICO" se diferencian solo por
/// una palabra y cualquier normalizacion "lista" acaba confundiendo DF con MC.
/// </summary>
public static class CatalogoEntidades
{
    /// <summary>Clave -> nombre canonico.</summary>
    public static readonly IReadOnlyDictionary<string, string> PorClave =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["AS"] = "Aguascalientes",
            ["BC"] = "Baja California",
            ["BS"] = "Baja California Sur",
            ["CC"] = "Campeche",
            ["CL"] = "Coahuila",
            ["CM"] = "Colima",
            ["CS"] = "Chiapas",
            ["CH"] = "Chihuahua",
            ["DF"] = "Ciudad de Mexico",
            ["DG"] = "Durango",
            ["GT"] = "Guanajuato",
            ["GR"] = "Guerrero",
            ["HG"] = "Hidalgo",
            ["JC"] = "Jalisco",
            ["MC"] = "Mexico",
            ["MN"] = "Michoacan",
            ["MS"] = "Morelos",
            ["NT"] = "Nayarit",
            ["NL"] = "Nuevo Leon",
            ["OC"] = "Oaxaca",
            ["PL"] = "Puebla",
            ["QT"] = "Queretaro",
            ["QR"] = "Quintana Roo",
            ["SP"] = "San Luis Potosi",
            ["SL"] = "Sinaloa",
            ["SR"] = "Sonora",
            ["TC"] = "Tabasco",
            ["TS"] = "Tamaulipas",
            ["TL"] = "Tlaxcala",
            ["VZ"] = "Veracruz",
            ["YN"] = "Yucatan",
            ["ZS"] = "Zacatecas",
            ["NE"] = "Nacido en el Extranjero",
        };

    /// <summary>Nombre impreso normalizado -> clave. Incluye las variantes historicas.</summary>
    private static readonly IReadOnlyDictionary<string, string> PorNombre = ConstruirIndiceNombres();

    private static Dictionary<string, string> ConstruirIndiceNombres()
    {
        var mapa = new Dictionary<string, string>(StringComparer.Ordinal);

        void Alias(string clave, params string[] nombres)
        {
            foreach (var n in nombres) mapa[Normalizar(n)] = clave;
        }

        // El nombre canonico de cada clave siempre entra.
        foreach (var kv in PorClave) mapa[Normalizar(kv.Value)] = kv.Key;

        Alias("AS", "Aguascalientes");
        Alias("BC", "Baja California", "Baja California Norte");
        Alias("BS", "Baja California Sur");
        Alias("CC", "Campeche");
        Alias("CL", "Coahuila", "Coahuila de Zaragoza");
        Alias("CM", "Colima");
        Alias("CS", "Chiapas");
        Alias("CH", "Chihuahua");
        // CDMX cambio de nombre en 2016; las constancias antiguas siguen diciendo Distrito Federal.
        Alias("DF", "Ciudad de Mexico", "Distrito Federal", "CDMX", "DF", "Mexico DF", "Mexico D F");
        Alias("DG", "Durango");
        Alias("GT", "Guanajuato");
        Alias("GR", "Guerrero");
        Alias("HG", "Hidalgo");
        Alias("JC", "Jalisco");
        // Ojo: "Mexico" a secas es el Estado de Mexico, no la CDMX ni el pais.
        Alias("MC", "Mexico", "Estado de Mexico", "Edo de Mexico", "Edo Mex");
        Alias("MN", "Michoacan", "Michoacan de Ocampo");
        Alias("MS", "Morelos");
        Alias("NT", "Nayarit");
        Alias("NL", "Nuevo Leon");
        Alias("OC", "Oaxaca");
        Alias("PL", "Puebla");
        Alias("QT", "Queretaro", "Queretaro de Arteaga");
        Alias("QR", "Quintana Roo");
        Alias("SP", "San Luis Potosi");
        Alias("SL", "Sinaloa");
        Alias("SR", "Sonora");
        Alias("TC", "Tabasco");
        Alias("TS", "Tamaulipas");
        Alias("TL", "Tlaxcala");
        Alias("VZ", "Veracruz", "Veracruz de Ignacio de la Llave");
        Alias("YN", "Yucatan");
        Alias("ZS", "Zacatecas");
        Alias("NE", "Nacido en el Extranjero", "Extranjero", "Nacida en el Extranjero", "NE");

        return mapa;
    }

    public static bool ClaveExiste(string? clave)
        => !string.IsNullOrEmpty(clave) && PorClave.ContainsKey(clave!);

    public static string? NombreDe(string? clave)
        => clave is not null && PorClave.TryGetValue(clave, out var n) ? n : null;

    /// <summary>
    /// Traduce el nombre impreso en el documento a la clave de 2 letras.
    /// Devuelve null si no reconoce el nombre; el llamador debe tratarlo como
    /// NoEvaluable, nunca como una discrepancia.
    /// </summary>
    public static string? ClaveDesdeNombre(string? nombreImpreso)
    {
        if (string.IsNullOrWhiteSpace(nombreImpreso)) return null;

        var norma = Normalizar(nombreImpreso!);
        if (norma.Length == 0) return null;

        if (PorNombre.TryGetValue(norma, out var clave)) return clave;

        // El OCR mete basura alrededor con frecuencia ("ENTIDAD: JALISCO ."), asi que
        // se admite que el nombre conocido este contenido. Gana la coincidencia mas
        // larga: "CIUDAD DE MEXICO" contiene "MEXICO", y sin esta regla DF y MC se
        // pisarian el uno al otro.
        string? mejor = null;
        var mejorLongitud = 0;
        var empatado = false;

        foreach (var kv in PorNombre)
        {
            if (kv.Key.Length < 5) continue;               // evita que "DF" o "NE" casen dentro de cualquier cosa
            if (!norma.Contains(kv.Key, StringComparison.Ordinal)) continue;

            if (kv.Key.Length > mejorLongitud)
            {
                mejor = kv.Value;
                mejorLongitud = kv.Key.Length;
                empatado = false;
            }
            else if (kv.Key.Length == mejorLongitud && kv.Value != mejor)
            {
                empatado = true;                            // dos entidades distintas, igual de largas
            }
        }

        return empatado ? null : mejor;
    }

    /// <summary>Mayusculas, sin acentos, sin puntuacion, espacios colapsados. Cultura invariante.</summary>
    public static string Normalizar(string texto)
    {
        var descompuesto = texto.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(descompuesto.Length);
        var espaciopendiente = false;

        foreach (var c in descompuesto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;

            if (char.IsLetterOrDigit(c))
            {
                if (espaciopendiente && sb.Length > 0) sb.Append(' ');
                espaciopendiente = false;
                sb.Append(char.ToUpperInvariant(c));
            }
            else
            {
                espaciopendiente = true;   // cualquier separador o puntuacion cuenta como un solo espacio
            }
        }

        return sb.ToString();
    }
}
