using Redabi.Curp.Modelo;

namespace Redabi.Curp.Contratos;

/// <summary>
/// Lectura del reverso de la credencial para votar del INE.
///
/// Hermano de <see cref="ICurpDocumentReader"/> y con las mismas garantias: procesa el
/// stream y lo descarta, no toca disco ni base de datos, y no persiste nada.
/// </summary>
public interface IIneDocumentReader
{
    /// <summary>
    /// Analiza un PDF y devuelve TODAS las credenciales que haya podido leer.
    ///
    /// Devolver una lista y no un objeto unico es deliberado: el mismo archivo puede traer
    /// el frente y el reverso fotografiados en la misma hoja, o dos credenciales
    /// distintas. Quedarse con la primera descartaria la segunda en silencio.
    ///
    /// Una lista vacia es un resultado legitimo, no un error: significa que no se detecto
    /// ninguna credencial legible.
    /// </summary>
    /// <exception cref="EntradaInvalidaException">El archivo no es un PDF utilizable.</exception>
    /// <exception cref="TimeoutException">El analisis supero el presupuesto de tiempo.</exception>
    Task<IneLecturaResultado> LeerAsync(Stream pdf, CancellationToken ct = default);
}
