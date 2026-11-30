using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;
using System.Security.Claims;
using System.Threading.Tasks;

namespace REDABI.API.Controllers.Notificaciones
{
    [Authorize]
    [Route("api/[controller]")]
    public class NotificacionesController : BaseApiController
    {
        private readonly INotificacionesService _notificacionesService;

        public NotificacionesController(INotificacionesService notificacionesService)
        {
            _notificacionesService = notificacionesService;
        }

        private int ObtenerUsuarioToken()
        {
            // El token trae "sub" (correo) antes que el id, y .NET mapea ambos a NameIdentifier.
            return ObtenerIdUsuarioLogueado() ?? 0;
        }

        [HttpGet]
        [Route("Contar")]
        public async Task<IActionResult> Contar()
        {
            return await HandleAsync(async () =>
            {
                int idUsuario = ObtenerUsuarioToken();
                var iNuevas = await _notificacionesService.Contar(idUsuario);
                return new NotificacionContarRespuestaDTO { iNuevas = iNuevas };
            }, "Notificaciones/Contar Exitoso");
        }

        [HttpGet]
        [Route("Listar")]
        public async Task<IActionResult> Listar([FromQuery] int iPagina = 1)
        {
            return await HandleAsync(async () =>
            {
                int idUsuario = ObtenerUsuarioToken();
                return await _notificacionesService.Listar(idUsuario, iPagina, 20);
            }, "Notificaciones/Listar Exitoso");
        }

        [HttpPut]
        [Route("MarcarVistas")]
        public async Task<IActionResult> MarcarVistas()
        {
            return await HandleAsync(async () =>
            {
                int idUsuario = ObtenerUsuarioToken();
                return await _notificacionesService.MarcarVistas(idUsuario);
            }, "Notificaciones/MarcarVistas Exitoso");
        }

        [HttpPut]
        [Route("Responder/{iCveNotificacion:int}")]
        public async Task<IActionResult> Responder(int iCveNotificacion, [FromBody] NotificacionResponderDTO modelo)
        {
            return await HandleAsync(async () =>
            {
                int idUsuario = ObtenerUsuarioToken();
                return await _notificacionesService.Responder(iCveNotificacion, idUsuario, modelo.iRespuesta);
            }, "Notificaciones/Responder Exitoso");
        }
    }
}
