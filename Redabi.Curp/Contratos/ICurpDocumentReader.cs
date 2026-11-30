using Redabi.Curp.Modelo;

namespace Redabi.Curp.Contratos;

/// <summary>
/// Punto de entrada del modulo. Recibe el PDF de una constancia de CURP y devuelve
/// los campos extraidos con confianza y origen por campo, las 8 verificaciones por
/// separado y una clasificacion en tres estados.
///
/// Esta interfaz es tambien la frontera de aislamiento: si algun dia el procesado
/// debe correr en un proceso aparte, se sustituye por un proxy que invoque al worker
/// sin que cambie nada aguas arriba.
/// </summary>
public interface ICurpDocumentReader
{
    /// <summary>
    /// Analiza un PDF. El stream se procesa y se descarta: nada toca disco.
    /// </summary>
    /// <exception cref="EntradaInvalidaException">
    /// El archivo no supera la validacion previa (tamano, magic bytes, paginas, cifrado).
    /// </exception>
    Task<CurpLecturaResultado> LeerAsync(Stream pdf, CancellationToken ct = default);

    /// <summary>
    /// Recalcula las 8 verificaciones sobre campos ya corregidos a mano, sin reprocesar
    /// el PDF. Existe para que el frontend no tenga que duplicar la logica de validacion
    /// en TypeScript cuando el usuario edita un campo mal leido.
    /// </summary>
    Task<IReadOnlyList<Verificacion>> RevalidarAsync(CamposCurp campos, CancellationToken ct = default);
}

/// <summary>El archivo de entrada no es procesable. Se lanza antes de leer contenido.</summary>
public sealed class EntradaInvalidaException : Exception
{
    public MotivoEntradaInvalida Motivo { get; }

    public EntradaInvalidaException(MotivoEntradaInvalida motivo, string mensaje) : base(mensaje)
        => Motivo = motivo;
}

public enum MotivoEntradaInvalida
{
    Vacio,
    DemasiadoGrande,
    NoEsPdf,
    DemasiadasPaginas,
    Cifrado,
    Corrupto
}
