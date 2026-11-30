using Redabi.Curp.Modelo;

namespace Redabi.Curp.Extraccion;

/// <summary>
/// Traduce las 8 verificaciones y la confianza de los campos a uno de los tres estados.
/// Toda la parametrizacion viene de <see cref="UmbralesOpciones"/>: aqui no hay ni un
/// numero magico, para poder recalibrar con datos reales sin recompilar.
/// </summary>
public static class ClasificadorEstado
{
    /// <summary>Verificaciones que solo dependen de la propia CURP.</summary>
    private static readonly CodigoVerificacion[] Intrinsecas =
    {
        CodigoVerificacion.Forma,
        CodigoVerificacion.Checksum,
        CodigoVerificacion.EntidadExiste,
        CodigoVerificacion.FechaRazonable,
    };

    /// <summary>Verificaciones que contrastan la CURP contra lo impreso en el documento.</summary>
    private static readonly CodigoVerificacion[] Cruzadas =
    {
        CodigoVerificacion.FechaCoherente,
        CodigoVerificacion.SexoCoherente,
        CodigoVerificacion.EntidadCoherente,
        CodigoVerificacion.HomoclaveSiglo,
        CodigoVerificacion.NombreCoherente,
    };

    public static bool EsCruzada(CodigoVerificacion c) => Array.IndexOf(Cruzadas, c) >= 0;

    /// <summary>
    /// Confianza global. Parte de la confianza del campo CURP (que es el objeto del
    /// modulo) y sube un poco por cada verificacion cruzada que pasa: son dos lecturas
    /// independientes del mismo dato y corroborarse vale.
    ///
    /// Nunca baja por verificaciones que no se pudieron evaluar. Una lectura de QR
    /// perfecta sobre un documento con el resto ilegible mantiene su 1.0 de confianza
    /// en la CURP; lo que impide darla por Valida es MinimoVerificacionesCruzadasParaValido,
    /// no un castigo en la confianza.
    /// </summary>
    public static double CalcularConfianzaGlobal(
        CamposCurp campos, IReadOnlyList<Verificacion> verificaciones, UmbralesOpciones umbrales)
    {
        if (!campos.Curp.TieneValor) return 0.0;

        var cruzadasQuePasan = verificaciones.Count(
            v => EsCruzada(v.Codigo) && v.Resultado == ResultadoVerificacion.Pasa);

        var fallidas = verificaciones.Count(v => v.Resultado == ResultadoVerificacion.Falla);

        // Confianza base ponderada
        double confianzaBase = campos.Curp.Confianza * 0.50;

        if (campos.Nombres.TieneValor)
            confianzaBase += campos.Nombres.Confianza * 0.25;

        if (campos.ApellidoPaterno.TieneValor)
            confianzaBase += campos.ApellidoPaterno.Confianza * 0.25;

        // Bono por verificaciones cruzadas aprobadas
        confianzaBase += (umbrales.BonoPorVerificacionCruzada * cruzadasQuePasan);

        // Penalizacion si hay fallas de coherencia o verificacion (ej. NombreCoherente o Checksum)
        if (fallidas > 0)
        {
            confianzaBase -= (0.35 * fallidas);
        }

        return Math.Clamp(confianzaBase, 0.0, 1.0);
    }

    /// <summary>
    /// Clasifica el resultado y acumula las advertencias que expliquen el porque.
    /// </summary>
    public static EstadoLectura Clasificar(
        IReadOnlyList<Verificacion> verificaciones,
        double confianzaGlobal,
        CorreccionChecksum? correccion,
        UmbralesOpciones umbrales,
        ICollection<string> advertencias)
    {
        // 1. Una contradiccion inequivoca es ErrorClaro, venga de donde venga.
        //    Tanto las intrinsecas (checksum roto, entidad inexistente) como las cruzadas
        //    (la CURP dice una fecha y el documento imprime otra) son inequivocas: no es
        //    que se haya leido mal, es que el documento no es coherente consigo mismo.
        var fallidas = verificaciones
            .Where(v => v.Resultado == ResultadoVerificacion.Falla)
            .ToList();

        if (fallidas.Count > 0)
        {
            foreach (var f in fallidas) advertencias.Add($"Verificacion {(int)f.Codigo} ({f.Codigo}): {f.Detalle}");
            return EstadoLectura.ErrorClaro;
        }

        // 2. Correccion ambigua: hay varias variantes plausibles y no se elige ninguna.
        if (correccion?.Ambiguo == true)
        {
            advertencias.Add(
                $"La correccion por checksum encontro {correccion.Candidatos.Count} variantes plausibles " +
                $"({string.Join(", ", correccion.Candidatos)}). No se elige ninguna.");
            return EstadoLectura.RequiereRevision;
        }

        if (correccion?.BusquedaTruncada == true)
        {
            advertencias.Add(
                "La busqueda de correcciones se detuvo en el tope de candidatos: puede haber variantes sin explorar.");
        }

        // 3. Sin ninguna CURP legible no hay nada que dar por bueno.
        var todasNoEvaluables = verificaciones.All(v => v.Resultado == ResultadoVerificacion.NoEvaluable);
        if (todasNoEvaluables)
        {
            advertencias.Add("No se extrajo ninguna CURP del documento por ninguna de las tres rutas.");
            return EstadoLectura.RequiereRevision;
        }

        // 4. Confianza por los suelos: el OCR no dio para nada aprovechable.
        if (confianzaGlobal < umbrales.ConfianzaMinimaRevision)
        {
            advertencias.Add(
                $"Confianza {confianzaGlobal:0.00} por debajo del minimo de revision ({umbrales.ConfianzaMinimaRevision:0.00}). " +
                "Conviene reescanear el documento antes de revisarlo a mano.");
            return EstadoLectura.RequiereRevision;
        }

        // 5. Nada corroboro la CURP contra lo impreso.
        var cruzadasQuePasan = verificaciones.Count(
            v => EsCruzada(v.Codigo) && v.Resultado == ResultadoVerificacion.Pasa);

        if (cruzadasQuePasan < umbrales.MinimoVerificacionesCruzadasParaValido)
        {
            advertencias.Add(
                $"Solo {cruzadasQuePasan} verificaciones cruzadas pasaron (se exigen " +
                $"{umbrales.MinimoVerificacionesCruzadasParaValido}). La CURP no se pudo contrastar " +
                "con los datos impresos en el documento.");
            return EstadoLectura.RequiereRevision;
        }

        // 6. Confianza insuficiente para dar por bueno sin mirar.
        if (confianzaGlobal < umbrales.ConfianzaMinimaValido)
        {
            advertencias.Add(
                $"Confianza {confianzaGlobal:0.00} por debajo del umbral de validez ({umbrales.ConfianzaMinimaValido:0.00}).");
            return EstadoLectura.RequiereRevision;
        }

        return EstadoLectura.Valido;
    }
}
