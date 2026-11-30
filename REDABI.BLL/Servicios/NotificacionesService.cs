using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios
{
    public class NotificacionesService : INotificacionesService
    {
        private readonly INotificacionesRepository _repositorio;

        public NotificacionesService(INotificacionesRepository repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<int> Contar(int idUsuario)
        {
            return await _repositorio.Contar(idUsuario);
        }

        public async Task<NotificacionListarRespuestaDTO> Listar(int idUsuario, int pagina = 1, int tamano = 20)
        {
            return await _repositorio.Listar(idUsuario, pagina, tamano);
        }

        public async Task<bool> MarcarVistas(int idUsuario)
        {
            return await _repositorio.MarcarVistas(idUsuario);
        }

        public async Task<bool> Responder(int idNotificacion, int idUsuario, short respuesta)
        {
            return await _repositorio.Responder(idNotificacion, idUsuario, respuesta);
        }
    }
}
