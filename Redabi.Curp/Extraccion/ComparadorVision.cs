using System.Globalization;
using Redabi.Curp.Modelo;
using Redabi.Curp.Validacion;

namespace Redabi.Curp.Extraccion;

/// <summary>
/// Enfrenta la lectura local (rutas 1-3) con la del modelo de vision (ruta 4), campo a
/// campo. Logica pura: no toca red, no depende del SDK de Anthropic y por eso se puede
/// probar entera sin credenciales.
///
/// La comparacion se hace SOBRE VALORES NORMALIZADOS, no sobre las cadenas crudas. Sin
/// eso, "JOSE MARIA" contra "José María" saldria como discrepancia y el informe se
/// llenaria de ruido tipografico que oculta las discrepancias de verdad. Cada campo se
/// normaliza segun lo que es, no todos igual: una CURP admite quitarle los espacios,
/// una fecha hay que interpretarla, y un nombre hay que quitarle los acentos.
///
/// Se devuelven los 9 campos SIEMPRE, tambien los que coinciden. Que dos rutas
/// independientes lean lo mismo es corroboracion y es justo el numero que decide si esta
/// ruta merece voto en el futuro; guardar solo las diferencias tiraria esa medida.
/// </summary>
public static class ComparadorVision
{
    /// <summary>
    /// Formatos de fecha que se aceptan del modelo. Se le pide ISO en el prompt, pero
    /// pedir no es garantizar: si devuelve el formato impreso en la constancia hay que
    /// entenderlo igual, o una fecha correcta contaria como discrepancia.
    /// </summary>
    private static readonly string[] FormatosFecha =
    {
        "yyyy-MM-dd", "dd/MM/yyyy", "dd-MM-yyyy", "yyyy/MM/dd", "ddMMyyyy", "yyyyMMdd",
    };

    /// <summary>Como hay que normalizar cada campo antes de compararlo.</summary>
    private enum Norma
    {
        /// <summary>Mayusculas sin espacios ni guiones. Para CURP, entidad y folio.</summary>
        Clave,

        /// <summary>Mayusculas, sin acentos, sin puntuacion, espacios colapsados. Para nombres.</summary>
        Texto,

        /// <summary>Se interpreta y se lleva a ISO 8601.</summary>
        Fecha,

        /// <summary>Una sola letra, H o M.</summary>
        Sexo,
    }

    public static IReadOnlyList<ComparacionCampo> Comparar(CamposCurp local, LecturaVision? vision)
    {
        if (local is null) throw new ArgumentNullException(nameof(local));
        if (vision is null) return Array.Empty<ComparacionCampo>();

        var pares = new (string Nombre, CampoExtraido Local, CampoVision Vision, Norma Norma)[]
        {
            ("Curp",              local.Curp,              vision.Curp,              Norma.Clave),
            ("Nombres",           local.Nombres,           vision.Nombres,           Norma.Texto),
            ("ApellidoPaterno",   local.ApellidoPaterno,   vision.ApellidoPaterno,   Norma.Texto),
            ("ApellidoMaterno",   local.ApellidoMaterno,   vision.ApellidoMaterno,   Norma.Texto),
            ("FechaNacimiento",   local.FechaNacimiento,   vision.FechaNacimiento,   Norma.Fecha),
            ("Sexo",              local.Sexo,              vision.Sexo,              Norma.Sexo),
            ("EntidadNacimiento", local.EntidadNacimiento, vision.EntidadNacimiento, Norma.Clave),
            ("Folio",             local.Folio,             vision.Folio,             Norma.Clave),
            ("FechaEmision",      local.FechaEmision,      vision.FechaEmision,      Norma.Fecha),
        };

        var salida = new List<ComparacionCampo>(pares.Length);

        foreach (var par in pares)
        {
            salida.Add(new ComparacionCampo
            {
                Campo = par.Nombre,
                Tipo = Clasificar(par.Local, par.Vision, par.Norma),
                Local = par.Local.Valor,
                Vision = par.Vision.Valor,
                OrigenLocal = par.Local.Origen,
                ConfianzaLocal = par.Local.Confianza,
                ConfianzaVision = par.Vision.Confianza,
            });
        }

        return salida;
    }

    /// <summary>
    /// Cuando merece la pena pagar la llamada del arbitro.
    ///
    /// Dos disparadores, y el segundo no es redundante: un documento puede salir
    /// RequiereRevision sin que haya ninguna discrepancia, simplemente porque no se leyo
    /// lo suficiente. Ese es justo el caso en el que el arbitro puede aportar, porque ve
    /// el documento y las dos lecturas a la vez.
    /// </summary>
    public static bool DebeArbitrar(IReadOnlyList<ComparacionCampo> comparacion, EstadoLectura estado)
    {
        if (comparacion is null || comparacion.Count == 0) return false;
        if (estado != EstadoLectura.Valido) return true;

        foreach (var c in comparacion)
        {
            if (c.Tipo == TipoComparacion.Difiere) return true;
        }

        return false;
    }

    // ---------------------------------------------------------------------------------
    private static TipoComparacion Clasificar(CampoExtraido local, CampoVision vision, Norma norma)
    {
        var hayLocal = local.TieneValor;
        var hayVision = vision.TieneValor;

        if (!hayLocal && !hayVision) return TipoComparacion.Ninguno;
        if (!hayVision) return TipoComparacion.SoloLocal;
        if (!hayLocal) return TipoComparacion.SoloVision;

        var a = Normalizar(local.Valor, norma);
        var b = Normalizar(vision.Valor, norma);

        // Una normalizacion que deja la cadena vacia (por ejemplo un valor que era solo
        // puntuacion) no se puede comparar: se trata como si el campo no estuviera, en
        // vez de hacer coincidir dos vacios y contarlo como corroboracion.
        if (a.Length == 0 && b.Length == 0) return TipoComparacion.Ninguno;
        if (a.Length == 0) return TipoComparacion.SoloVision;
        if (b.Length == 0) return TipoComparacion.SoloLocal;

        return string.Equals(a, b, StringComparison.Ordinal)
            ? TipoComparacion.Coincide
            : TipoComparacion.Difiere;
    }

    private static string Normalizar(string? valor, Norma norma)
    {
        if (string.IsNullOrWhiteSpace(valor)) return string.Empty;

        switch (norma)
        {
            case Norma.Clave:
                return CurpEstructura.Normalizar(valor);

            // Se reutiliza el normalizador de CatalogoEntidades: mayusculas, sin acentos,
            // sin puntuacion y espacios colapsados es exactamente lo que hace falta aqui.
            // Esta en esa clase por historia, no porque sea especifico de entidades.
            case Norma.Texto:
                return CatalogoEntidades.Normalizar(valor!);

            case Norma.Fecha:
                return NormalizarFecha(valor!);

            case Norma.Sexo:
                var s = CatalogoEntidades.Normalizar(valor!);
                if (s.Length == 0) return string.Empty;
                // "HOMBRE" / "MUJER" / "H" / "M" acaban todos en su inicial.
                return s[0] == 'H' || s[0] == 'M' ? s.Substring(0, 1) : s;

            default:
                return CurpEstructura.Normalizar(valor);
        }
    }

    /// <summary>
    /// Lleva la fecha a ISO 8601 si se deja interpretar. Si no, devuelve el texto
    /// normalizado tal cual: es preferible marcar una discrepancia que no se entiende a
    /// descartar el campo en silencio.
    /// </summary>
    private static string NormalizarFecha(string valor)
    {
        var limpio = CatalogoEntidades.Normalizar(valor).Replace(" ", "-");

        if (DateTime.TryParseExact(
                limpio, FormatosFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
        {
            return fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        return limpio;
    }
}
