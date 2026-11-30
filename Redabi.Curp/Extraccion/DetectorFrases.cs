using Redabi.Curp.Modelo;
using Redabi.Curp.Validacion;

namespace Redabi.Curp.Extraccion;

/// <summary>
/// Busca frases concretas en el texto del documento, por ejemplo la marca
/// "CURP Certificada: verificada con el Registro Civil".
///
/// Por que NO se compara la cadena tal cual: sobre texto de OCR una comparacion exacta
/// falla en cuanto se cuela un caracter, y sobre un escaneo de baja resolucion eso pasa
/// casi siempre. Tampoco sirve una expresion regular rigida por el mismo motivo.
///
/// Lo que se hace es medir COBERTURA DE PALABRAS: se normaliza todo, se descartan las
/// palabras vacias (de, con, el...) que no aportan nada a la identificacion, y se cuenta
/// que fraccion de las palabras significativas de la frase aparece en el documento dentro
/// de una ventana razonable. Asi "CURP CERTIFICADA VERIFICADA REGISTRO CIVIL" se sigue
/// reconociendo aunque el OCR se coma una palabra o le cambie una letra.
///
/// La similitud se devuelve siempre, detectada o no. Un 0.80 con umbral 0.85 es
/// informacion util para recalibrar; un simple "no" no lo es.
/// </summary>
public sealed class DetectorFrases
{
    /// <summary>
    /// Palabras que no aportan a la identificacion de una frase. Se descartan de la
    /// busqueda porque aparecen en cualquier documento y solo diluyen la medida.
    /// </summary>
    private static readonly HashSet<string> Vacias = new(StringComparer.Ordinal)
    {
        "DE", "DEL", "LA", "EL", "LOS", "LAS", "CON", "Y", "A", "EN", "POR", "PARA", "UN", "UNA",
    };

    /// <summary>
    /// Ventana de busqueda, en palabras, proporcional al tamano de la frase.
    ///
    /// Una ventana fija y ancha es un error medido, no teorico: con 40 palabras, la frase
    /// "CURP Certificada: verificada con el Registro Civil" daba 0.60 de similitud en un
    /// documento que probablemente no la contiene, porque CURP y REGISTRO aparecen sueltas
    /// en el encabezado ("Clave Unica de Registro de Poblacion") y caian dentro de la
    /// ventana. Tres veces el numero de palabras buscadas deja margen para que el OCR
    /// meta basura entre medias sin admitir coincidencias desperdigadas por la pagina.
    /// </summary>
    private static int Ventana(int palabrasBuscadas) => Math.Max(8, palabrasBuscadas * 3);

    public IReadOnlyList<FraseDetectada> Detectar(
        string? texto, IReadOnlyList<FraseBuscada> frases, double similitudMinima, OrigenDato origen)
    {
        if (frases.Count == 0) return Array.Empty<FraseDetectada>();

        var palabrasDocumento = Palabras(texto);

        var resultados = new List<FraseDetectada>(frases.Count);
        foreach (var frase in frases)
        {
            resultados.Add(Evaluar(frase, palabrasDocumento, similitudMinima, origen));
        }

        return resultados;
    }

    // ---------------------------------------------------------------------------------
    private static FraseDetectada Evaluar(
        FraseBuscada frase, IReadOnlyList<string> documento, double similitudMinima, OrigenDato origen)
    {
        var buscadas = Palabras(frase.Texto).Where(p => !Vacias.Contains(p)).ToList();

        var vacio = new FraseDetectada
        {
            Clave = frase.Clave,
            Frase = frase.Texto,
            Detectada = false,
            Similitud = 0.0,
            Origen = OrigenDato.Ninguno,
        };

        if (buscadas.Count == 0 || documento.Count == 0) return vacio;

        // Se busca la ventana del documento que mas palabras de la frase contiene.
        var mejorCobertura = 0;
        var mejorInicio = -1;
        var mejorFin = -1;

        for (var inicio = 0; inicio < documento.Count; inicio++)
        {
            var pendientes = new List<string>(buscadas);
            var ultima = inicio;
            var encontradas = 0;

            var fin = Math.Min(documento.Count, inicio + Ventana(buscadas.Count));
            for (var i = inicio; i < fin && pendientes.Count > 0; i++)
            {
                var indice = pendientes.FindIndex(p => SonLaMisma(p, documento[i]));
                if (indice < 0) continue;

                pendientes.RemoveAt(indice);
                encontradas++;
                ultima = i;
            }

            if (encontradas <= mejorCobertura) continue;

            mejorCobertura = encontradas;
            mejorInicio = inicio;
            mejorFin = ultima;

            if (mejorCobertura == buscadas.Count) break;   // no se puede mejorar
        }

        var similitud = mejorCobertura / (double)buscadas.Count;
        var detectada = similitud >= similitudMinima;

        return new FraseDetectada
        {
            Clave = frase.Clave,
            Frase = frase.Texto,
            Detectada = detectada,
            Similitud = similitud,
            Origen = detectada ? origen : OrigenDato.Ninguno,
            TextoEncontrado = detectada && mejorInicio >= 0
                ? string.Join(" ", documento.Skip(mejorInicio).Take(mejorFin - mejorInicio + 1))
                : null,
        };
    }

    /// <summary>
    /// Dos palabras son la misma si coinciden, o si difieren en un solo caracter y son
    /// suficientemente largas. Es la tolerancia minima que hace falta para el OCR
    /// (CERTIFICADA / CERTIFICAOA) sin empezar a confundir palabras distintas.
    /// </summary>
    internal static bool SonLaMisma(string buscada, string encontrada)
    {
        if (string.Equals(buscada, encontrada, StringComparison.Ordinal)) return true;

        // Por debajo de 5 caracteres, una letra de diferencia ya es otra palabra.
        if (buscada.Length < 5) return false;
        if (Math.Abs(buscada.Length - encontrada.Length) > 1) return false;

        return DistanciaMenorOIgualAUno(buscada, encontrada);
    }

    /// <summary>
    /// Distancia de edicion acotada a 1. No se usa un Levenshtein completo a proposito:
    /// solo hace falta saber si es 0, 1 o mas, y asi se resuelve en una pasada.
    /// </summary>
    private static bool DistanciaMenorOIgualAUno(string a, string b)
    {
        if (a.Length == b.Length)
        {
            var diferencias = 0;
            for (var i = 0; i < a.Length; i++)
            {
                if (a[i] == b[i]) continue;
                if (++diferencias > 1) return false;
            }
            return true;
        }

        // Longitudes distintas en 1: una insercion o un borrado.
        var corta = a.Length < b.Length ? a : b;
        var larga = a.Length < b.Length ? b : a;

        var i1 = 0;
        var i2 = 0;
        var saltos = 0;

        while (i1 < corta.Length && i2 < larga.Length)
        {
            if (corta[i1] == larga[i2])
            {
                i1++;
                i2++;
                continue;
            }

            if (++saltos > 1) return false;
            i2++;
        }

        return true;
    }

    /// <summary>Palabras del texto, en mayusculas, sin acentos y sin puntuacion.</summary>
    internal static IReadOnlyList<string> Palabras(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return Array.Empty<string>();

        // Se reutiliza el normalizador del catalogo de entidades: mayusculas, sin acentos,
        // puntuacion convertida en separador. Un solo sitio que mantener.
        var normalizado = CatalogoEntidades.Normalizar(texto!);

        return normalizado.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }
}
