using Redabi.Curp.Modelo;

namespace Redabi.Curp.Contratos;

/// <summary>
/// Ruta 4: lectura del documento por un modelo de vision (Claude).
///
/// Vive en el nucleo como interfaz y no como implementacion por el mismo motivo que
/// IOcrEngine: aqui no aparece ningun tipo del SDK de Anthropic, asi que Redabi.Curp
/// conserva su target net6.0 y sigue compilando y funcionando sin red ni credenciales.
/// La implementacion esta en Redabi.Curp.Vision, que si depende del SDK y solo apunta
/// a net8.0.
///
/// IMPORTANTE - lo que esta ruta NO hace: no fusiona. Su resultado no entra en
/// CurpDocumentReader.Fusionar, no toca CamposCurp, no altera Estado ni ConfianzaGlobal.
/// Se reporta al lado de la lectura local para poder medir si merece la pena darle voto.
/// Un modelo de vision alucina; el digito verificador no. Mientras no haya medida sobre
/// documentos reales, quien decide sigue siendo el checksum.
///
/// Las dos operaciones LANZAN si fallan (sin credenciales, 429, sin red). El llamador las
/// envuelve y degrada a la lectura local, que es lo que impide que esta ruta pueda causar
/// una regresion.
/// </summary>
public interface IExtractorVision
{
    /// <summary>
    /// Agente 1, lector. Una sola llamada por documento: el PDF entero mas el esquema de
    /// salida. Corre en todos los documentos.
    ///
    /// <paramref name="pdf"/> son los bytes ya validados por ValidadorEntradaPdf: esta
    /// ruta nunca ve un archivo que la validacion de entrada haya rechazado.
    /// </summary>
    Task<LecturaVision> LeerAsync(byte[] pdf, CancellationToken ct = default);

    /// <summary>
    /// Agente 2, arbitro. Recibe el documento y las dos lecturas enfrentadas y dictamina
    /// campo por campo. Solo se le llama cuando hay algo que dirimir, porque es la llamada
    /// cara: razona con esfuerzo alto.
    ///
    /// Recibe <paramref name="vision"/> (lo que leyo el agente 1),
    /// <paramref name="comparacion"/> (los 9 campos ya enfrentados por ComparadorVision, que
    /// incluye el valor local de cada uno con su ruta de origen y su confianza) y
    /// <paramref name="verificaciones"/> (las 9 cruzadas con su resultado).
    ///
    /// No se pasa el CamposCurp local por separado: la comparacion ya lo lleva dentro y
    /// alineado campo a campo, y mandarlo dos veces solo gastaria tokens en repetirse.
    /// </summary>
    Task<VeredictoArbitro> ArbitrarAsync(
        byte[] pdf,
        LecturaVision vision,
        IReadOnlyList<ComparacionCampo> comparacion,
        IReadOnlyList<Verificacion> verificaciones,
        CancellationToken ct = default);
}
