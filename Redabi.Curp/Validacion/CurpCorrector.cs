using Redabi.Curp.Modelo;

namespace Redabi.Curp.Validacion;

/// <summary>
/// Correccion asistida por checksum para lecturas de OCR.
///
/// Sustituye los pares que el OCR confunde tipicamente (0/O, 1/I, 1/L, 5/S, 8/B,
/// 2/Z, 6/G) respetando que posiciones admiten letra y cuales digito, y se queda
/// con las variantes plausibles.
///
/// La busqueda esta acotada a proposito. Sin tope crece de forma exponencial con el
/// numero de caracteres confundibles: una CURP con varios ceros y oes genera miles
/// de variantes y convierte una peticion en un bucle de CPU.
///
/// Politica de resultado, deliberadamente conservadora:
///   - exactamente 1 candidato plausible -> se usa y se baja la confianza
///   - varios candidatos plausibles      -> ambiguo, se devuelven todos y NO se elige
///   - ninguno                           -> no hay correccion posible
/// </summary>
public static class CurpCorrector
{
    /// <summary>Pares de confusion, ya expandidos en ambos sentidos.</summary>
    private static readonly IReadOnlyDictionary<char, char[]> Confusiones =
        new Dictionary<char, char[]>
        {
            ['0'] = new[] { 'O' },
            ['O'] = new[] { '0' },
            ['1'] = new[] { 'I', 'L' },
            ['I'] = new[] { '1' },
            ['L'] = new[] { '1' },
            ['5'] = new[] { 'S' },
            ['S'] = new[] { '5' },
            ['8'] = new[] { 'B' },
            ['B'] = new[] { '8' },
            ['2'] = new[] { 'Z' },
            ['Z'] = new[] { '2' },
            ['6'] = new[] { 'G' },
            ['G'] = new[] { '6' },
        };

    /// <summary>
    /// Alternativas admisibles para un caracter en una posicion concreta (0-indexada).
    ///
    /// La posicion 18 (indice 17, el propio digito verificador) nunca admite sustitucion:
    /// todas sus confusiones son letras y esa posicion solo acepta digito. Es correcto,
    /// el digito verificador es el ancla contra la que se comprueban las variantes, no
    /// algo que se pueda ajustar para que cuadren.
    /// </summary>
    private static IEnumerable<char> AlternativasPara(char c, int indice0)
    {
        if (!Confusiones.TryGetValue(char.ToUpperInvariant(c), out var alternativas)) yield break;

        foreach (var a in alternativas)
        {
            // La posicion 17 (homoclave, 0-indexada 16) admite letra o digito; el resto no.
            if (CurpEstructura.PosicionEsDigito(indice0) && !char.IsDigit(a)) continue;
            if (CurpEstructura.PosicionEsLetra(indice0) && !char.IsLetter(a)) continue;
            yield return a;
        }
    }

    /// <summary>
    /// Un candidato cuenta si ademas de forma y checksum es POSIBLE: la fecha existe,
    /// no es futura y la edad no supera el maximo.
    ///
    /// Filtrar imposibles no es elegir entre variantes validas: es no admitir como valida
    /// una que la verificacion 7 tumbaria acto seguido. Sin este filtro el corrector es
    /// casi inutil en la practica. Motivo: cuando la homoclave es '0' u 'O', ambas producen
    /// el MISMO digito verificador (indice('O') - indice('0') = 25, por el peso 2 de esa
    /// posicion = 50, multiplo de 10), asi que casi toda correccion saldria "ambigua"
    /// aunque una de las dos variantes implique haber nacido en 2090.
    ///
    /// Medido sobre corrupciones de un caracter de CURP sinteticas (ver
    /// _verificacion/verificar-algoritmo.js): 20 de 42 unicas sin el filtro, 42 de 42 con el.
    ///
    /// Esta es una desviacion deliberada de la especificacion literal, documentada en el README.
    ///
    /// Publico porque FusionadorVision necesita exactamente este criterio: cuando la ruta
    /// de OCR y la de vision dan dos CURP distintas y AMBAS pasan el checksum, la unica
    /// forma de dirimir es cual de las dos implica una persona que puede existir. Es el
    /// mismo problema del parrafo anterior visto desde otro lado.
    /// </summary>
    public static bool EsPlausible(string? variante, DateTime hoy, int edadMaxima)
    {
        if (string.IsNullOrEmpty(variante)) return false;

        if (!CurpEstructura.FormaValida(variante)) return false;
        if (!CurpDigitoVerificador.EsCorrecto(variante)) return false;

        var desglose = CurpEstructura.Desglosar(variante);
        if (desglose?.FechaNacimiento is null) return false;

        var fecha = desglose.FechaNacimiento.Value;
        if (fecha > hoy) return false;

        return VerificadorCruzado.CalcularEdad(fecha, hoy) <= edadMaxima;
    }

    /// <summary>
    /// Busca variantes plausibles a distancia de edicion acotada.
    /// La entrada debe venir ya normalizada (mayusculas, 18 caracteres).
    /// </summary>
    /// <param name="curp">Lectura a corregir, normalizada a 18 caracteres en mayusculas.</param>
    /// <param name="opciones">Topes de la busqueda y si esta habilitada.</param>
    /// <param name="edadMaxima">Edad maxima admitida por el filtro de plausibilidad.</param>
    /// <param name="hoy">Fecha de referencia. Parametrizada para poder fijarla en las pruebas.</param>
    public static CorreccionChecksum Intentar(
        string? curp, CorreccionOpciones opciones, int edadMaxima = 120, DateTime? hoy = null)
    {
        var vacio = new CorreccionChecksum { Original = curp };

        if (!opciones.Habilitada) return vacio;
        if (string.IsNullOrEmpty(curp) || curp!.Length != 18) return vacio;

        var fechaHoy = (hoy ?? DateTime.Today).Date;
        var maxSustituciones = Math.Max(1, opciones.MaximoSustituciones);
        var maxCandidatos = Math.Max(1, opciones.MaximoCandidatos);

        var validos = new List<string>();
        var vistos = new HashSet<string>(StringComparer.Ordinal) { curp };
        var nivelActual = new List<string> { curp };

        var generados = 0;
        var truncada = false;

        // Recorrido en anchura por distancia de edicion: las correcciones de una sola
        // sustitucion se encuentran antes que las de dos.
        for (var profundidad = 1; profundidad <= maxSustituciones && !truncada; profundidad++)
        {
            var siguienteNivel = new List<string>();

            foreach (var origen in nivelActual)
            {
                for (var i = 0; i < 18 && !truncada; i++)
                {
                    foreach (var alternativa in AlternativasPara(origen[i], i))
                    {
                        var variante = string.Concat(origen.AsSpan(0, i), alternativa.ToString(), origen.AsSpan(i + 1));
                        if (!vistos.Add(variante)) continue;

                        if (++generados > maxCandidatos)
                        {
                            truncada = true;
                            break;
                        }

                        siguienteNivel.Add(variante);

                        if (EsPlausible(variante, fechaHoy, edadMaxima)) validos.Add(variante);
                    }
                }

                if (truncada) break;
            }

            nivelActual = siguienteNivel;
            if (nivelActual.Count == 0) break;
        }

        return new CorreccionChecksum
        {
            Original = curp,
            Candidatos = validos,
            CorregidoAutomaticamente = validos.Count == 1,
            Ambiguo = validos.Count > 1,
            BusquedaTruncada = truncada,
        };
    }
}
