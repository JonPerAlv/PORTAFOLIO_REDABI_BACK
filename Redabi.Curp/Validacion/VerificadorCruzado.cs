using System.Globalization;
using Redabi.Curp.Modelo;

namespace Redabi.Curp.Validacion;

/// <summary>
/// Las 9 verificaciones internas. Es la parte que mas confianza aporta sin consultar
/// nada externo: la CURP codifica fecha, sexo y entidad, y esos mismos datos vienen
/// impresos por separado en el documento. Son dos lecturas independientes.
///
/// Cada verificacion se devuelve por separado con su propio resultado. No hay booleano
/// global, a proposito: los umbrales se recalibran despues sobre estos resultados sin
/// tener que reprocesar los PDFs.
///
/// Las comparaciones cruzadas (4, 5, 6, 8, 9) devuelven NoEvaluable cuando el campo impreso
/// no se pudo leer. NoEvaluable no es Falla: el documento no se contradice, simplemente
/// no hay con que contrastar.
/// </summary>
public static class VerificadorCruzado
{
    /// <summary>
    /// Ejecuta las 9 verificaciones. Los campos impresos deben venir ya normalizados:
    /// fecha en ISO yyyy-MM-dd, sexo en "H"/"M", entidad en clave de 2 letras.
    /// </summary>
    /// <param name="campos">Campos extraidos del documento, ya normalizados.</param>
    /// <param name="umbrales">Umbrales de calibracion; de aqui sale la edad maxima.</param>
    /// <param name="hoy">Fecha de referencia. Parametrizada para poder fijarla en las pruebas.</param>
    public static IReadOnlyList<Verificacion> Ejecutar(
        CamposCurp campos, UmbralesOpciones umbrales, DateTime? hoy = null)
    {
        var fechaHoy = (hoy ?? DateTime.Today).Date;
        var curp = CurpEstructura.Normalizar(campos.Curp.Valor);

        // Sin CURP no hay nada que verificar. Todo NoEvaluable: no es que el documento
        // se contradiga, es que no se pudo leer. El clasificador lo lleva a RequiereRevision.
        if (curp.Length == 0)
        {
            return Enum.GetValues(typeof(CodigoVerificacion))
                       .Cast<CodigoVerificacion>()
                       .Select(c => Verificacion.NoEvaluable(c, "No se extrajo ninguna CURP del documento."))
                       .ToList();
        }

        var desglose = CurpEstructura.Desglosar(curp);

        return new List<Verificacion>(9)
        {
            VerificarForma(curp),
            VerificarChecksum(curp),
            VerificarEntidadExiste(curp),
            VerificarFechaCoherente(desglose, campos.FechaNacimiento),
            VerificarSexoCoherente(desglose, campos.Sexo),
            VerificarEntidadCoherente(desglose, campos.EntidadNacimiento),
            VerificarFechaRazonable(desglose, fechaHoy, umbrales.EdadMaximaAnios),
            VerificarHomoclaveSiglo(desglose, campos.FechaNacimiento),
            VerificarNombreCoherente(curp, campos),
        };
    }

    // 1 -------------------------------------------------------------------------------
    private static Verificacion VerificarForma(string curp)
    {
        const CodigoVerificacion c = CodigoVerificacion.Forma;

        if (curp.Length != 18)
            return Verificacion.Falla(c, "La CURP tiene " + curp.Length + " caracteres, se esperaban 18.");

        return CurpEstructura.FormaValida(curp)
            ? Verificacion.Pasa(c, "La CURP cumple el patron de 18 caracteres.")
            : Verificacion.Falla(c, "La CURP no cumple el patron de 18 caracteres.");
    }

    // 2 -------------------------------------------------------------------------------
    private static Verificacion VerificarChecksum(string curp)
    {
        const CodigoVerificacion c = CodigoVerificacion.Checksum;

        if (curp.Length != 18)
            return Verificacion.Falla(c, "Longitud incorrecta: no se puede calcular el digito verificador.");

        try
        {
            var esperado = CurpDigitoVerificador.Calcular(curp);
            return esperado == curp[17]
                ? Verificacion.Pasa(c, "Digito verificador correcto (" + esperado + ").")
                : Verificacion.Falla(c, "Digito verificador incorrecto: se esperaba " + esperado + " y llego " + curp[17] + ".");
        }
        catch (ArgumentException ex)
        {
            return Verificacion.Falla(c, ex.Message);
        }
    }

    // 3 -------------------------------------------------------------------------------
    private static Verificacion VerificarEntidadExiste(string curp)
    {
        const CodigoVerificacion c = CodigoVerificacion.EntidadExiste;

        if (curp.Length < 13)
            return Verificacion.Falla(c, "La CURP es demasiado corta para contener la clave de entidad.");

        var clave = curp.Substring(11, 2);
        return CatalogoEntidades.ClaveExiste(clave)
            ? Verificacion.Pasa(c, "Clave de entidad " + clave + " (" + CatalogoEntidades.NombreDe(clave) + ") valida.")
            : Verificacion.Falla(c, "Clave de entidad " + clave + " inexistente.");
    }

    // 4 -------------------------------------------------------------------------------
    private static Verificacion VerificarFechaCoherente(CurpDesglose? desglose, CampoExtraido fechaImpresa)
    {
        const CodigoVerificacion c = CodigoVerificacion.FechaCoherente;

        if (desglose is null)
            return Verificacion.NoEvaluable(c, "La CURP no tiene forma valida: no se puede desglosar la fecha.");

        var impresa = LeerFechaIso(fechaImpresa.Valor);
        if (impresa is null)
            return Verificacion.NoEvaluable(c, "No se leyo la fecha de nacimiento impresa en el documento.");

        var digitosImpresos = CurpEstructura.ADigitosFecha(impresa.Value);
        if (!string.Equals(digitosImpresos, desglose.FechaAaMmDd, StringComparison.Ordinal))
        {
            return Verificacion.Falla(c,
                "La CURP codifica " + desglose.FechaAaMmDd + " (AAMMDD) y el documento imprime " +
                impresa.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + " (" + digitosImpresos + ").");
        }

        return Verificacion.Pasa(c,
            "La fecha codificada en la CURP coincide con la impresa (" +
            impresa.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ").");
    }

    // 5 -------------------------------------------------------------------------------
    private static Verificacion VerificarSexoCoherente(CurpDesglose? desglose, CampoExtraido sexoImpreso)
    {
        const CodigoVerificacion c = CodigoVerificacion.SexoCoherente;

        if (desglose is null)
            return Verificacion.NoEvaluable(c, "La CURP no tiene forma valida: no se puede leer el sexo codificado.");

        var impreso = sexoImpreso.Valor?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(impreso))
            return Verificacion.NoEvaluable(c, "No se leyo el sexo impreso en el documento.");

        if (impreso is not ("H" or "M"))
            return Verificacion.NoEvaluable(c, "El sexo impreso " + impreso + " no se pudo normalizar a H o M.");

        return impreso![0] == desglose.Sexo
            ? Verificacion.Pasa(c, "El sexo codificado en la CURP coincide con el impreso (" + impreso + ").")
            : Verificacion.Falla(c, "La CURP codifica " + desglose.Sexo + " y el documento imprime " + impreso + ".");
    }

    // 6 -------------------------------------------------------------------------------
    private static Verificacion VerificarEntidadCoherente(CurpDesglose? desglose, CampoExtraido entidadImpresa)
    {
        const CodigoVerificacion c = CodigoVerificacion.EntidadCoherente;

        if (desglose is null)
            return Verificacion.NoEvaluable(c, "La CURP no tiene forma valida: no se puede leer la entidad codificada.");

        var clave = entidadImpresa.Valor?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(clave))
            return Verificacion.NoEvaluable(c, "No se leyo la entidad de nacimiento impresa en el documento.");

        if (!CatalogoEntidades.ClaveExiste(clave))
            return Verificacion.NoEvaluable(c, "La entidad impresa " + clave + " no se pudo normalizar a una clave conocida.");

        return string.Equals(clave, desglose.Entidad, StringComparison.Ordinal)
            ? Verificacion.Pasa(c, "La entidad codificada coincide con la impresa (" + clave + " = " + CatalogoEntidades.NombreDe(clave) + ").")
            : Verificacion.Falla(c,
                "La CURP codifica " + desglose.Entidad + " (" + CatalogoEntidades.NombreDe(desglose.Entidad) +
                ") y el documento imprime " + clave + " (" + CatalogoEntidades.NombreDe(clave) + ").");
    }

    // 7 -------------------------------------------------------------------------------
    private static Verificacion VerificarFechaRazonable(CurpDesglose? desglose, DateTime hoy, int edadMaxima)
    {
        const CodigoVerificacion c = CodigoVerificacion.FechaRazonable;

        if (desglose is null)
            return Verificacion.NoEvaluable(c, "La CURP no tiene forma valida: no se puede desglosar la fecha.");

        if (desglose.FechaNacimiento is null)
            return Verificacion.Falla(c,
                "La fecha codificada en la CURP (" + desglose.FechaAaMmDd + ") no corresponde a un dia real.");

        var fecha = desglose.FechaNacimiento.Value;
        var fechaTexto = fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        if (fecha > hoy)
            return Verificacion.Falla(c, "La fecha de nacimiento " + fechaTexto + " es futura.");

        var edad = CalcularEdad(fecha, hoy);
        if (edad > edadMaxima)
            return Verificacion.Falla(c,
                "La fecha de nacimiento " + fechaTexto + " implica " + edad + " anios (maximo " + edadMaxima + ").");

        return Verificacion.Pasa(c, "Fecha de nacimiento " + fechaTexto + ", " + edad + " anios.");
    }

    // 8 -------------------------------------------------------------------------------
    private static Verificacion VerificarHomoclaveSiglo(CurpDesglose? desglose, CampoExtraido fechaImpresa)
    {
        const CodigoVerificacion c = CodigoVerificacion.HomoclaveSiglo;

        if (desglose is null)
            return Verificacion.NoEvaluable(c, "La CURP no tiene forma valida: no se puede leer la homoclave.");

        var impresa = LeerFechaIso(fechaImpresa.Valor);
        if (impresa is null)
        {
            return Verificacion.NoEvaluable(c,
                "No se leyo la fecha impresa: sin ella no hay con que contrastar el siglo que implica la homoclave.");
        }

        var sigloImpreso = impresa.Value.Year < 2000 ? 1900 : 2000;
        var tipo = char.IsDigit(desglose.Homoclave) ? "digito" : "letra";

        if (sigloImpreso != desglose.SigloBase)
        {
            var implica = desglose.SigloBase == 1900 ? "anterior al 2000" : "del 2000 en adelante";
            return Verificacion.Falla(c,
                "La homoclave " + desglose.Homoclave + " es un " + tipo + ", que implica nacimiento " + implica +
                ", pero el documento imprime " + impresa.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".");
        }

        return Verificacion.Pasa(c,
            "La homoclave " + desglose.Homoclave + " (" + tipo + ") es coherente con el ano impreso " + impresa.Value.Year + ".");
    }

    // ---------------------------------------------------------------------------------
    private static DateTime? LeerFechaIso(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return null;

        return DateTime.TryParseExact(
            valor!.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var fecha)
            ? fecha.Date
            : null;
    }

    internal static int CalcularEdad(DateTime nacimiento, DateTime hoy)
    {
        var edad = hoy.Year - nacimiento.Year;
        if (nacimiento.Date > hoy.AddYears(-edad).Date) edad--;
        return edad;
    }

    // 9 -------------------------------------------------------------------------------
    /// <summary>
    /// Las cuatro primeras letras de la CURP contra el nombre impreso.
    ///
    /// Es la corroboracion mas fuerte que queda cuando la constancia no imprime ni fecha
    /// ni sexo. Y es mas exigente de lo que parece: la entidad impresa coincide por
    /// casualidad con demasiada frecuencia (MEXICO aparece por todo el documento), pero
    /// que cuadren a la vez la inicial del primer apellido, su vocal interna, la inicial
    /// del segundo y la del nombre no pasa por azar.
    ///
    /// Solo se declara Falla cuando hay nombre impreso y NO cuadra con la clave. Sin
    /// apellidos separados ni posibilidad de deducirlos, es NoEvaluable.
    /// </summary>
    private static Verificacion VerificarNombreCoherente(string curp, CamposCurp campos)
    {
        const CodigoVerificacion c = CodigoVerificacion.NombreCoherente;

        if (curp.Length < 4)
        {
            return Verificacion.NoEvaluable(c, "La CURP no tiene las cuatro letras iniciales.");
        }

        // Si los campos YA vienen separados —el QR los trae asi— se comprueban tal cual.
        //
        // Antes se volvian a juntar en una cadena y se le pedia al separador que los
        // repartiera otra vez. Con nombres o apellidos compuestos ese reparto no es unico
        // ("FLOR DE LIS LOPEZ JIMENEZ" admite mas de una particion), el separador devolvia
        // null, y el documento acababa en Falla pese a ser correcto: se tiraba la
        // separacion que ya se tenia para despues echar en falta esa misma informacion.
        if (campos.ApellidoPaterno.TieneValor
            && campos.Nombres.TieneValor
            && SeparadorNombre.Coincide(
                campos.Nombres.Valor,
                campos.ApellidoPaterno.Valor,
                campos.ApellidoMaterno.Valor,
                curp))
        {
            return Verificacion.Pasa(
                c, $"Las iniciales de la CURP ({curp[..4]}) cuadran con los apellidos y nombres leidos.");
        }

        var partido = SeparadorNombre.Separar(NombreCompleto(campos), curp);
        if (partido is not null)
        {
            return Verificacion.Pasa(
                c, $"Las iniciales de la CURP ({curp[..4]}) cuadran con el nombre impreso.");
        }

        // Sin apellido no se declara Falla, y la distincion es importante.
        //
        // Que no haya apellido separado significa una de dos: no se leyo nada, o el
        // documento trae el nombre en una sola linea y no se pudo repartir. En el segundo
        // caso NO se puede saber si el nombre contradice a la clave o si el OCR leyo mal
        // el nombre. Medido: un documento con la CURP perfectamente leida del QR traia
        // siete palabras de basura de OCR en el campo del nombre; declararlo Falla lo
        // mandaba a ErrorClaro, que es afirmar mucho mas de lo que se sabe.
        //
        // Cuando el documento SI rotula los apellidos por separado y aun asi no cuadran,
        // eso si es una contradiccion entre dos lecturas limpias, y ahi si es Falla.
        if (!campos.ApellidoPaterno.TieneValor)
        {
            return Verificacion.NoEvaluable(
                c,
                campos.Nombres.TieneValor
                    ? "El nombre venia en una sola linea y no se pudo repartir en apellidos: " +
                      "no hay forma de contrastarlo con la clave."
                    : "No se leyo el nombre impreso en el documento.");
        }

        return Verificacion.Falla(
            c,
            $"Los apellidos impresos no cuadran con las cuatro letras iniciales de la CURP ({curp[..4]}). " +
            "Puede ser un error de lectura o un documento que no corresponde a esa clave.");
    }

    /// <summary>
    /// El nombre en una sola cadena, venga en un campo o en tres. El separador necesita el
    /// nombre completo, y hay constancias que lo imprimen entero en una linea.
    /// </summary>
    private static string NombreCompleto(CamposCurp campos)
    {
        var partes = new[]
        {
            campos.Nombres.Valor,
            campos.ApellidoPaterno.Valor,
            campos.ApellidoMaterno.Valor,
        };

        return string.Join(" ", partes.Where(p => !string.IsNullOrWhiteSpace(p)));
    }
}
