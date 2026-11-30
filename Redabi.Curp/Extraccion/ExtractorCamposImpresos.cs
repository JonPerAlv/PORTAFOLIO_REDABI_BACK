using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Redabi.Curp.Modelo;
using Redabi.Curp.Validacion;

namespace Redabi.Curp.Extraccion;

/// <summary>
/// Extrae los campos impresos del texto de la constancia usando anclas por etiqueta.
///
/// Trabaja sobre texto ya obtenido, venga de la capa nativa del PDF o del OCR: la
/// tecnica es la misma y asi hay un solo sitio que mantener cuando RENAPO cambie el
/// formato.
///
/// Aviso de expectativas: la CURP se localiza por patron y es fiable. Los nombres, el
/// folio y las fechas dependen de que la etiqueta se haya leido bien, y sobre un
/// escaneo mediocre eso falla con frecuencia. Por eso cada campo lleva su propia
/// confianza y por eso existe el estado RequiereRevision: no se pretende que estos
/// campos salgan siempre, se pretende saber cuando no salieron.
///
/// Cuando un campo no se puede normalizar (una fecha ilegible, un sexo que no es ni
/// HOMBRE ni MUJER) el Valor queda a null y el texto leido se conserva en TextoCrudo.
/// Asi la verificacion cruzada correspondiente sale NoEvaluable en vez de Falla.
/// </summary>
public sealed class ExtractorCamposImpresos
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(2);
    private static readonly RegexOptions Opciones = RegexOptions.Compiled | RegexOptions.CultureInvariant;

    /// <summary>Etiquetas conocidas, para recortar el valor cuando se cuela la siguiente.</summary>
    private static readonly string[] Etiquetas =
    {
        "CURP", "NOMBRE", "NOMBRES", "PRIMER APELLIDO", "SEGUNDO APELLIDO",
        "APELLIDO PATERNO", "APELLIDO MATERNO", "FECHA DE NACIMIENTO", "SEXO",
        "ENTIDAD DE NACIMIENTO", "ENTIDAD DE REGISTRO", "ENTIDAD", "FOLIO",
        "FECHA DE EMISION", "FECHA DE EXPEDICION", "CLAVE UNICA", "REGISTRO DE POBLACION",
        "NACIONALIDAD", "DOCUMENTO PROBATORIO", "ANIO DE REGISTRO", "NUM ACTA", "TOMO", "FOJA",
    };

    // El grupo de valor admite vacio a proposito: en la constancia real de RENAPO la
    // etiqueta y su valor van en LINEAS DISTINTAS. Si el grupo exigiera contenido, la
    // expresion no casaria y el campo se perderia entero. Cuando el valor no esta en la
    // misma linea, Capturar lo busca en las siguientes.
    private static readonly Regex ReNombres = new(
        @"NOMBRE\s*\(?S?\)?[ \t]*:?[ \t]*([^\r\n]*)", Opciones, Timeout);

    private static readonly Regex RePaterno = new(
        @"(?:PRIMER\s+APELLIDO|APELLIDO\s+PATERNO)[ \t]*:?[ \t]*([^\r\n]*)", Opciones, Timeout);

    private static readonly Regex ReMaterno = new(
        @"(?:SEGUNDO\s+APELLIDO|APELLIDO\s+MATERNO)[ \t]*:?[ \t]*([^\r\n]*)", Opciones, Timeout);

    private static readonly Regex ReFechaNacimiento = new(
        @"FECHA\s+DE\s+NACIMIENTO[ \t]*:?[ \t]*([^\r\n]*)", Opciones, Timeout);

    private static readonly Regex ReSexo = new(
        @"SEXO[ \t]*:?[ \t]*([^\r\n]*)", Opciones, Timeout);

    // La constancia suele rotular "Entidad de registro", que es donde se registro el
    // nacimiento, mientras que las posiciones 12-13 de la CURP codifican la entidad de
    // NACIMIENTO. Casi siempre coinciden, pero no es lo mismo: alguien nacido en Puebla
    // y registrado en la CDMX tiene PL en la CURP y "Ciudad de Mexico" impreso. Por eso
    // se prefiere la etiqueta de nacimiento cuando existe, y por eso la verificacion 6
    // puede fallar de forma legitima en esos casos: es un aviso para revisar, no una
    // prueba de fraude. Anotado en el README.
    private static readonly Regex ReEntidadNacimiento = new(
        @"ENTIDAD\s+DE\s+NACIMIENTO[ \t]*:?[ \t]*([^\r\n]*)", Opciones, Timeout);

    private static readonly Regex ReEntidad = new(
        @"ENTIDAD(?:\s+DE\s+(?:NACIMIENTO|REGISTRO))?[ \t]*:?[ \t]*([^\r\n]*)", Opciones, Timeout);

    private static readonly Regex ReFolio = new(
        @"FOLIO[ \t]*:?[ \t]*([^\r\n]*)", Opciones, Timeout);

    /// <summary>Token de folio dentro del valor ya localizado.</summary>
    private static readonly Regex ReTokenFolio = new(
        @"[A-Z0-9][A-Z0-9\-\/]{3,29}", Opciones, Timeout);

    private static readonly Regex ReFechaEmision = new(
        @"FECHA\s+DE\s+(?:EMISION|EXPEDICION)[ \t]*:?[ \t]*([^\r\n]*)", Opciones, Timeout);

    /// <summary>dd/MM/yyyy, dd-MM-yyyy, yyyy-MM-dd o "12 DE ENERO DE 1990".</summary>
    private static readonly Regex ReFechaNumerica = new(
        @"(\d{1,2})\s*[\/\-\.]\s*(\d{1,2})\s*[\/\-\.]\s*(\d{2,4})", Opciones, Timeout);

    private static readonly Regex ReFechaIso = new(
        @"(\d{4})\s*[\/\-\.]\s*(\d{1,2})\s*[\/\-\.]\s*(\d{1,2})", Opciones, Timeout);

    private static readonly Regex ReFechaLarga = new(
        @"(\d{1,2})\s+DE\s+([A-Z]+)\s+DE\s+(\d{4})", Opciones, Timeout);

    private static readonly IReadOnlyDictionary<string, int> Meses =
        new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["ENERO"] = 1, ["FEBRERO"] = 2, ["MARZO"] = 3, ["ABRIL"] = 4,
            ["MAYO"] = 5, ["JUNIO"] = 6, ["JULIO"] = 7, ["AGOSTO"] = 8,
            ["SEPTIEMBRE"] = 9, ["SETIEMBRE"] = 9, ["OCTUBRE"] = 10,
            ["NOVIEMBRE"] = 11, ["DICIEMBRE"] = 12,
        };

    /// <summary>
    /// Extrae los 9 campos del texto. La CURP se busca por patron en todo el texto, no
    /// por etiqueta: es mas fiable y funciona igual si la etiqueta se leyo mal.
    /// </summary>
    /// <param name="texto">Texto crudo del documento.</param>
    /// <param name="origen">Ruta de la que salio el texto.</param>
    /// <param name="confianzaBase">Confianza que corresponde a esa ruta.</param>
    public CamposCurp Extraer(string? texto, OrigenDato origen, double confianzaBase)
    {
        var campos = new CamposCurp();
        if (string.IsNullOrWhiteSpace(texto)) return campos;

        var t = NormalizarConservandoLineas(texto!);

        // CURP por patron sobre todo el texto.
        var encontradas = CurpEstructura.Buscar(t);
        if (encontradas.Count > 0)
        {
            // Si hay varias, gana la que pase el checksum; si ninguna pasa, la primera.
            var elegida = encontradas.FirstOrDefault(CurpDigitoVerificador.EsCorrecto) ?? encontradas[0];
            var confianza = CurpDigitoVerificador.EsCorrecto(elegida) ? confianzaBase : confianzaBase * 0.7;
            campos.Curp = CampoExtraido.De(elegida, confianza, origen, elegida);
        }

        campos.Nombres = TextoSimple(t, ReNombres, origen, confianzaBase);
        campos.ApellidoPaterno = TextoSimple(t, RePaterno, origen, confianzaBase);
        campos.ApellidoMaterno = TextoSimple(t, ReMaterno, origen, confianzaBase);
        campos.Folio = Folio(t, origen, confianzaBase);

        campos.FechaNacimiento = Fecha(t, ReFechaNacimiento, origen, confianzaBase);
        campos.FechaEmision = Fecha(t, ReFechaEmision, origen, confianzaBase);
        campos.Sexo = Sexo(t, origen, confianzaBase);
        campos.EntidadNacimiento = Entidad(t, origen, confianzaBase);

        return campos;
    }

    // ---------------------------------------------------------------------------------
    // Capturar ya devuelve el valor recortado en la siguiente etiqueta y sin puntuacion
    // de los bordes, venga de la misma linea o de la de abajo.
    private static CampoExtraido TextoSimple(string texto, Regex re, OrigenDato origen, double confianza)
    {
        var valor = Capturar(texto, re);

        return string.IsNullOrEmpty(valor)
            ? CampoExtraido.Vacio
            : CampoExtraido.De(valor, confianza, origen, valor);
    }

    /// <summary>
    /// El folio es un token alfanumerico, no una linea entera: se localiza la etiqueta y
    /// se extrae el token de dentro del valor.
    /// </summary>
    private static CampoExtraido Folio(string texto, OrigenDato origen, double confianza)
    {
        var crudo = Capturar(texto, ReFolio);
        if (string.IsNullOrEmpty(crudo)) return CampoExtraido.Vacio;

        var token = ReTokenFolio.Match(crudo!);

        return token.Success
            ? CampoExtraido.De(token.Value, confianza, origen, crudo)
            : new CampoExtraido { Valor = null, Confianza = 0.0, Origen = origen, TextoCrudo = crudo };
    }

    private static CampoExtraido Fecha(string texto, Regex re, OrigenDato origen, double confianza)
    {
        var crudo = Capturar(texto, re);
        if (string.IsNullOrEmpty(crudo)) return CampoExtraido.Vacio;

        var fecha = InterpretarFecha(crudo);

        // Sin fecha interpretable el Valor queda a null: la verificacion cruzada saldra
        // NoEvaluable, que es la verdad, y no Falla.
        return fecha is null
            ? new CampoExtraido { Valor = null, Confianza = 0.0, Origen = origen, TextoCrudo = crudo.Trim() }
            : CampoExtraido.De(
                fecha.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), confianza, origen, crudo.Trim());
    }

    private static CampoExtraido Sexo(string texto, OrigenDato origen, double confianza)
    {
        var recortado = Capturar(texto, ReSexo);
        if (string.IsNullOrEmpty(recortado)) return CampoExtraido.Vacio;

        string? normalizado = null;
        if (recortado.StartsWith("HOMBRE", StringComparison.Ordinal) ||
            recortado.StartsWith("MASCULINO", StringComparison.Ordinal) ||
            recortado == "H")
        {
            normalizado = "H";
        }
        else if (recortado.StartsWith("MUJER", StringComparison.Ordinal) ||
                 recortado.StartsWith("FEMENINO", StringComparison.Ordinal) ||
                 recortado == "M")
        {
            normalizado = "M";
        }

        return normalizado is null
            ? new CampoExtraido { Valor = null, Confianza = 0.0, Origen = origen, TextoCrudo = recortado }
            : CampoExtraido.De(normalizado, confianza, origen, recortado);
    }

    private static CampoExtraido Entidad(string texto, OrigenDato origen, double confianza)
    {
        // Primero la etiqueta de nacimiento, que es la que corresponde a la CURP.
        var recortado = Capturar(texto, ReEntidadNacimiento) ?? Capturar(texto, ReEntidad);
        if (string.IsNullOrEmpty(recortado)) return CampoExtraido.Vacio;

        var clave = CatalogoEntidades.ClaveDesdeNombre(recortado);

        return clave is null
            ? new CampoExtraido { Valor = null, Confianza = 0.0, Origen = origen, TextoCrudo = recortado }
            : CampoExtraido.De(clave, confianza, origen, recortado);
    }

    // ---------------------------------------------------------------------------------
    /// <summary>
    /// Localiza la etiqueta y devuelve su valor, que puede estar en la misma linea o en
    /// la siguiente.
    ///
    /// La constancia real de RENAPO usa el segundo formato: cada rotulo va en su propia
    /// linea y el dato debajo. Un extractor que solo mire la misma linea pierde SEXO,
    /// FECHA DE NACIMIENTO, los apellidos y el folio, que es exactamente lo que pasaba
    /// antes de esta version. Se admiten los dos formatos porque tambien hay PDF cuya
    /// capa de texto viene toda seguida.
    /// </summary>
    private static string? Capturar(string texto, Regex re)
    {
        try
        {
            var m = re.Match(texto);
            if (!m.Success) return null;

            // En la misma linea basta un caracter: "Sexo: H" es un valor legitimo.
            var mismaLinea = RecortarEnSiguienteEtiqueta(m.Groups[1].Value).Trim(Recortables);
            if (EsValorUtil(mismaLinea, minimoAlfanumerico: 1)) return mismaLinea;

            return ValorEnLineasSiguientes(texto, m.Index + m.Length);
        }
        catch (RegexMatchTimeoutException)
        {
            return null;
        }
    }

    private static readonly char[] Recortables = { ' ', ':', '-', '.', ',', ';', '|' };

    /// <summary>
    /// Un valor sirve si tiene contenido alfanumerico suficiente y no es, el mismo, otra
    /// etiqueta. Lo segundo importa: en un formulario de dos columnas es habitual que
    /// debajo de un rotulo venga otro rotulo antes que el dato.
    ///
    /// El minimo se pide distinto segun de donde salga el valor. En la misma linea que la
    /// etiqueta basta un caracter, porque "Sexo: H" es legitimo. En las lineas siguientes
    /// se exigen dos: ahi el riesgo es recoger un numero de pagina o un resto de maqueta.
    /// </summary>
    private static bool EsValorUtil(string? valor, int minimoAlfanumerico)
    {
        if (string.IsNullOrWhiteSpace(valor)) return false;
        if (valor!.Count(char.IsLetterOrDigit) < minimoAlfanumerico) return false;
        return !EsSoloEtiqueta(valor);
    }

    private static bool EsSoloEtiqueta(string linea)
    {
        var original = linea.Count(char.IsLetterOrDigit);
        if (original == 0) return true;

        var resto = linea;
        foreach (var etiqueta in Etiquetas)
        {
            resto = resto.Replace(etiqueta, " ", StringComparison.Ordinal);
        }

        var quedan = resto.Count(char.IsLetterOrDigit);

        // Solo es un rotulo si quitar las etiquetas conocidas se llevo por delante casi
        // todo. La comparacion con el original importa: sin ella, un valor corto y
        // legitimo como la "H" de Sexo se tomaria por etiqueta y se descartaria.
        return quedan < original && quedan < 2;
    }

    /// <summary>
    /// Recorre las lineas posteriores a la etiqueta y devuelve la primera con contenido
    /// util.
    ///
    /// El margen es de dos lineas, no mas. En un formulario el dato va justo debajo del
    /// rotulo; la segunda linea cubre un separador o una linea en blanco. Ampliarlo hace
    /// que un campo sin valor se lleve el del campo siguiente, y un dato equivocado con
    /// confianza 0.95 es peor que un campo vacio: el vacio deja la verificacion cruzada
    /// en NoEvaluable, el equivocado la hace fallar.
    /// </summary>
    private static string? ValorEnLineasSiguientes(string texto, int desde)
    {
        const int maximoLineas = 2;

        var saltoActual = texto.IndexOf('\n', desde);
        if (saltoActual < 0) return null;

        var posicion = saltoActual + 1;

        for (var n = 0; n < maximoLineas && posicion < texto.Length; n++)
        {
            var fin = texto.IndexOf('\n', posicion);
            if (fin < 0) fin = texto.Length;

            var linea = texto.Substring(posicion, fin - posicion);
            var valor = RecortarEnSiguienteEtiqueta(linea).Trim(Recortables);

            if (EsValorUtil(valor, minimoAlfanumerico: 2)) return valor;

            posicion = fin + 1;
        }

        return null;
    }

    /// <summary>
    /// Corta el valor donde empieza la siguiente etiqueta conocida. En un PDF cuya capa
    /// de texto viene en una sola linea, "NOMBRE JUAN PRIMER APELLIDO PEREZ" se leeria
    /// entero como el nombre si no se recorta aqui.
    /// </summary>
    internal static string RecortarEnSiguienteEtiqueta(string valor)
    {
        // Con menos de dos caracteres no hay nada que recortar, y ademas IndexOf lanzaria:
        // desde que el grupo de valor admite vacio, aqui llega la cadena vacia cada vez
        // que la etiqueta esta sola en su linea.
        if (valor.Length < 2) return valor.Trim();

        var corte = valor.Length;

        foreach (var etiqueta in Etiquetas)
        {
            // Se busca a partir del caracter 1 para no cortar en la propia etiqueta capturada.
            var i = valor.IndexOf(etiqueta, 1, StringComparison.Ordinal);
            if (i > 0 && i < corte) corte = i;
        }

        return valor.Substring(0, corte).Trim();
    }

    internal static DateTime? InterpretarFecha(string texto)
    {
        var t = texto.ToUpperInvariant();

        var iso = ReFechaIso.Match(t);
        if (iso.Success && TryFecha(int.Parse(iso.Groups[1].Value), int.Parse(iso.Groups[2].Value),
                                    int.Parse(iso.Groups[3].Value), out var fIso))
            return fIso;

        var larga = ReFechaLarga.Match(t);
        if (larga.Success && Meses.TryGetValue(larga.Groups[2].Value, out var mes) &&
            TryFecha(int.Parse(larga.Groups[3].Value), mes, int.Parse(larga.Groups[1].Value), out var fLarga))
            return fLarga;

        var num = ReFechaNumerica.Match(t);
        if (num.Success)
        {
            var dia = int.Parse(num.Groups[1].Value);
            var m = int.Parse(num.Groups[2].Value);
            var anio = int.Parse(num.Groups[3].Value);

            // Anio de dos digitos: se resuelve con la ventana estandar de .NET (00-29 -> 2000s).
            if (num.Groups[3].Value.Length == 2)
                anio = anio <= 29 ? 2000 + anio : 1900 + anio;

            if (TryFecha(anio, m, dia, out var fNum)) return fNum;

            // En Mexico el formato es dd/MM/yyyy. Solo si eso no da una fecha real se
            // prueba MM/dd/yyyy, por si el documento venia en formato estadounidense.
            if (TryFecha(anio, dia, m, out var fAlt)) return fAlt;
        }

        return null;
    }

    private static bool TryFecha(int anio, int mes, int dia, out DateTime fecha)
    {
        fecha = default;
        if (anio is < 1800 or > 2200) return false;
        if (mes is < 1 or > 12) return false;
        if (dia < 1 || dia > DateTime.DaysInMonth(anio, mes)) return false;

        fecha = new DateTime(anio, mes, dia);
        return true;
    }

    /// <summary>
    /// Mayusculas sin acentos, espacios colapsados, pero CONSERVANDO los saltos de linea:
    /// la estructura por lineas es lo que separa una etiqueta de la siguiente.
    /// </summary>
    internal static string NormalizarConservandoLineas(string texto)
    {
        var descompuesto = texto.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(descompuesto.Length);
        var espacioPendiente = false;

        foreach (var c in descompuesto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;

            if (c is '\n' or '\r')
            {
                if (sb.Length > 0 && sb[sb.Length - 1] != '\n') sb.Append('\n');
                espacioPendiente = false;
                continue;
            }

            if (char.IsWhiteSpace(c))
            {
                espacioPendiente = sb.Length > 0;
                continue;
            }

            // El espacio pendiente no se emite al principio de una linea: si no,
            // cada linea del documento saldria con sangria y las anclas por etiqueta
            // dejarian de casar.
            if (espacioPendiente && sb.Length > 0 && sb[sb.Length - 1] != '\n')
            {
                sb.Append(' ');
            }
            espacioPendiente = false;

            sb.Append(char.ToUpperInvariant(c));
        }

        return sb.ToString();
    }
}
