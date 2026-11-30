using REDABI.DTO;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios.Contrato
{
    public interface INotificacionesRepository
    {
        Task<int> Contar(int idUsuario);
        Task<NotificacionListarRespuestaDTO> Listar(int idUsuario, int pagina = 1, int tamano = 20);
        Task<bool> MarcarVistas(int idUsuario);
        Task<bool> Responder(int idNotificacion, int idUsuario, short respuesta);
    }
}
