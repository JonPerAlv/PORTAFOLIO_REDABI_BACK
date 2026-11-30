using Redabi.Curp.Modelo;

namespace Redabi.Curp.Contratos;

/// <summary>
/// PUNTO DE EXTENSION. No se implementa en este piloto y esta fuera de su alcance.
///
/// Aqui conecta el equipo que haga la comparacion contra base de datos o contra el
/// registro del usuario. CurpDocumentReader recibe un IEnumerable de esta interfaz
/// (vacio por defecto) y concatena lo que devuelvan a la lista de Verificaciones,
/// sin que haya que tocar la cascada de extraccion ni el clasificador.
///
/// Para conectarlo:
///   services.AddSingleton&lt;IVerificadorExterno, MiComparadorContraBd&gt;();
///
/// Si las verificaciones externas deben influir en el estado final, ampliar tambien
/// ClasificadorEstado: hoy solo pondera las 8 internas.
/// </summary>
public interface IVerificadorExterno
{
    Task<IReadOnlyList<Verificacion>> VerificarAsync(CamposCurp campos, CancellationToken ct = default);
}
