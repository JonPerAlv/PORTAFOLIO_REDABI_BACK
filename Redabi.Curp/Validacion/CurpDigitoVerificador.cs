namespace Redabi.Curp.Validacion;

/// <summary>
/// Digito verificador (posicion 18) de la CURP.
///
/// Fuente del algoritmo: RENAPO, https://consultas.curp.gob.mx/CurpSP/
///
///     diccionario = "0123456789ABCDEFGHIJKLMN&#209;OPQRSTUVWXYZ"
///     suma = SUM( indice(curp[i]) * (18 - i) )  para i de 0 a 16
///     digito = (10 - (suma mod 10)) mod 10
///
/// Dos cuidados que este codigo toma de forma explicita:
///
/// 1. ENCODING. La &#209; ocupa el indice 24 del diccionario. Se escribe como escape
///    "\u00D1" para que el archivo fuente sea ASCII puro y el resultado no dependa
///    de con que codificacion se guarde ni de que la lea el compilador.
///
/// 2. CULTURA. La busqueda del indice NO usa String.IndexOf: se hace contra un
///    diccionario precomputado con comparador ordinal. String.IndexOf(char) ya es
///    ordinal en .NET, pero String.IndexOf(string) no lo es, y esa diferencia es
///    justo el tipo de error que sobrevive anos sin que nadie lo note.
/// </summary>
public static class CurpDigitoVerificador
{
    private const string Diccionario = "0123456789ABCDEFGHIJKLMN\u00D1OPQRSTUVWXYZ";

    private static readonly IReadOnlyDictionary<char, int> Indices = ConstruirIndices();

    private static Dictionary<char, int> ConstruirIndices()
    {
        // EqualityComparer<char>.Default es ordinal por construccion: no hay cultura de por medio.
        var mapa = new Dictionary<char, int>(Diccionario.Length);
        for (var i = 0; i < Diccionario.Length; i++)
        {
            mapa[Diccionario[i]] = i;
        }
        return mapa;
    }

    /// <summary>Indice de un caracter en el diccionario, o -1 si no pertenece.</summary>
    public static int IndiceDe(char c) => Indices.TryGetValue(c, out var i) ? i : -1;

    /// <summary>
    /// Calcula el digito verificador a partir de los 17 primeros caracteres.
    /// Acepta una cadena de 17 o de 18: en el segundo caso ignora el ultimo.
    /// </summary>
    /// <returns>El digito '0'-'9'.</returns>
    /// <exception cref="ArgumentException">
    /// La longitud no es 17 ni 18, o hay un caracter fuera del diccionario.
    /// No se silencia mapeando a 0: un caracter desconocido es un error de lectura,
    /// no un cero, y tratarlo como cero produce checksums "validos" por accidente.
    /// </exception>
    public static char Calcular(string curp)
    {
        if (curp is null) throw new ArgumentNullException(nameof(curp));
        if (curp.Length is not (17 or 18))
            throw new ArgumentException($"Se esperaban 17 o 18 caracteres, llegaron {curp.Length}.", nameof(curp));

        var suma = 0;
        for (var i = 0; i < 17; i++)
        {
            var indice = IndiceDe(curp[i]);
            if (indice < 0)
                throw new ArgumentException(
                    $"Caracter no valido '{curp[i]}' (U+{(int)curp[i]:X4}) en la posicion {i + 1}.", nameof(curp));

            suma += indice * (18 - i);
        }

        var digito = (10 - (suma % 10)) % 10;
        return (char)('0' + digito);
    }

    /// <summary>true si la CURP de 18 caracteres tiene el digito verificador correcto.</summary>
    public static bool EsCorrecto(string? curp18)
    {
        if (string.IsNullOrEmpty(curp18) || curp18!.Length != 18) return false;

        try
        {
            return Calcular(curp18) == curp18[17];
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
