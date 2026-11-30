using System.Globalization;
using Redabi.Curp.Modelo;
using Redabi.Curp.Validacion;

namespace Redabi.Curp.Extraccion;

/// <summary>
/// Parseo del contenido del QR de RENAPO, que trae los datos ya separados en campos.
///
/// El modulo asumia antes que el QR era "CURP|ENTIDAD|NN|" y se quedaba solo con la CURP,
/// reconstruyendo el nombre a partir del texto impreso. Medido sobre constancias reales,
/// el QR trae DIEZ campos, con los apellidos y los nombres ya separados:
///
///   [0] CURP            CUFC010604MTCRRRA8
///   [1] (vacio)
///   [2] primer apellido DE LA CRUZ
///   [3] segundo apellido FRIAS
///   [4] nombres         MARIA DEL CARMEN
///   [5] sexo            MUJER            (palabra completa, no H/M)
///   [6] fecha nacimiento 04/06/2001      (dd/MM/yyyy)
///   [7] entidad         TABASCO          (nombre, sin acentos)
///   [8] clave entidad   27               (numerica, no la de dos letras de la CURP)
///   [9] (vacio)
///
/// Eso importa porque el reparto del nombre impreso es ambiguo justo donde mas duele: en
/// apellidos compuestos ("DE LA CRUZ", "DE LA O") y en nombres compuestos ("MARIA DEL
/// CARMEN", "MARIA DE LOS SANTOS"). Ninguna heuristica puede resolverlos; el QR no
/// necesita resolverlos porque vienen en campos distintos.
///
/// Los campos [1] y [9] salieron vacios en todas las constancias medidas, pero eso NO se
/// da por garantizado: solo se leen por indice los campos que se usan.
/// </summary>
internal static class CamposDesdeQr
{
    /// <summary>Minimo de separadores para considerar que el payload es de este formato.</summary>
    private const int SeparadoresMinimos = 8;

    private const int IdxCurp = 0;
    private const int IdxApellidoPaterno = 2;
    private const int IdxApellidoMaterno = 3;
    private const int IdxNombres = 4;
    private const int IdxSexo = 5;
    private const int IdxFechaNacimiento = 6;
    private const int IdxEntidad = 7;

    /// <summary>
    /// Intenta leer los campos del payload. Devuelve false si no tiene la forma esperada o
    /// si la CURP no valida: sin una CURP con digito verificador correcto no hay nada que
    /// respaldar el resto de los campos, y medio parseo es peor que ninguno.
    /// </summary>
    public static bool TryLeer(string? payload, double confianza, out CamposCurp campos)
    {
        campos = new CamposCurp();

        if (string.IsNullOrWhiteSpace(payload)) return false;
        if (payload!.Count(c => c == '|') < SeparadoresMinimos) return false;

        var partes = payload.Split('|');
        if (partes.Length <= IdxEntidad) return false;

        var curp = Texto(partes, IdxCurp)?.ToUpperInvariant();
        if (!CurpDigitoVerificador.EsCorrecto(curp)) return false;

        campos.Curp = CampoExtraido.De(curp, confianza, OrigenDato.Qr, payload);

        campos.ApellidoPaterno = Cadena(partes, IdxApellidoPaterno, confianza);
        campos.ApellidoMaterno = Cadena(partes, IdxApellidoMaterno, confianza);
        campos.Nombres = Cadena(partes, IdxNombres, confianza);
        campos.Sexo = Sexo(partes, confianza);
        campos.FechaNacimiento = Fecha(partes, confianza);
        campos.EntidadNacimiento = Entidad(partes, confianza);

        return true;
    }

    private static string? Texto(string[] partes, int indice)
    {
        if (indice >= partes.Length) return null;
        var valor = partes[indice].Trim();
        return valor.Length == 0 ? null : valor;
    }

    private static CampoExtraido Cadena(string[] partes, int indice, double confianza)
    {
        var valor = Texto(partes, indice);
        return valor is null
            ? CampoExtraido.Vacio
            : CampoExtraido.De(valor, confianza, OrigenDato.Qr, valor);
    }

    /// <summary>El QR trae la palabra completa; el modelo espera "H" o "M".</summary>
    private static CampoExtraido Sexo(string[] partes, double confianza)
    {
        var crudo = Texto(partes, IdxSexo);
        if (crudo is null) return CampoExtraido.Vacio;

        var normalizado = crudo.ToUpperInvariant() switch
        {
            "HOMBRE" or "H" or "MASCULINO" => "H",
            "MUJER" or "M" or "FEMENINO" => "M",
            _ => null,
        };

        // Un valor inesperado se conserva en crudo con el Valor a null, igual que hace el
        // extractor del texto impreso: asi la verificacion sale NoEvaluable en vez de
        // fallar por un dato que nadie ha leido mal, solo escrito distinto.
        return normalizado is null
            ? CampoExtraido.De(null, 0, OrigenDato.Ninguno, crudo)
            : CampoExtraido.De(normalizado, confianza, OrigenDato.Qr, crudo);
    }

    /// <summary>dd/MM/yyyy en el QR; el modelo espera ISO 8601.</summary>
    private static CampoExtraido Fecha(string[] partes, double confianza)
    {
        var crudo = Texto(partes, IdxFechaNacimiento);
        if (crudo is null) return CampoExtraido.Vacio;

        var fecha = ExtractorCamposImpresos.InterpretarFecha(crudo);
        return fecha is null
            ? CampoExtraido.De(null, 0, OrigenDato.Ninguno, crudo)
            : CampoExtraido.De(
                fecha.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                confianza, OrigenDato.Qr, crudo);
    }

    /// <summary>
    /// Se usa el NOMBRE de la entidad (campo 7), no la clave numerica (campo 8).
    ///
    /// La clave del campo 8 es la numerica de INEGI (27 = Tabasco) y el modelo trabaja con
    /// la de dos letras que va dentro de la propia CURP (TC). Traducir de una a otra
    /// exigiria una segunda tabla; el nombre ya lo resuelve con la que hay.
    /// </summary>
    private static CampoExtraido Entidad(string[] partes, double confianza)
    {
        var crudo = Texto(partes, IdxEntidad);
        if (crudo is null) return CampoExtraido.Vacio;

        var clave = CatalogoEntidades.ClaveDesdeNombre(crudo);
        return clave is null
            ? CampoExtraido.De(null, 0, OrigenDato.Ninguno, crudo)
            : CampoExtraido.De(clave, confianza, OrigenDato.Qr, crudo);
    }
}
