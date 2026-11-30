using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.API.Controllers;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;
using System;
using System.Threading.Tasks;

namespace REDABI.API.Controllers.Avisos
{
    [Route("api/[controller]")]
    [Authorize]
    public class AvisosController : BaseApiController
    {
        private readonly IAvisosService _service;

        public AvisosController(IAvisosService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("Listar")]
        public async Task<IActionResult> Listar([FromQuery] bool soloActivos = true)
        {
            var userId = ObtenerIdUsuarioLogueado() ?? 0;
            return await HandleAsync(async () => await _service.Listar(soloActivos, userId), "Avisos/Listar Exitoso");
        }

        [HttpGet]
        [Route("Obtener/{id:int}")]
        public async Task<IActionResult> Obtener(int id)
        {
            return await HandleAsync(async () => await _service.Obtener(id), "Avisos/Obtener Exitoso");
        }

        [HttpPost]
        [Route("Upsert")]
        public async Task<IActionResult> Upsert([FromBody] REDABI_AvisoDTO item)
        {
            var userId = ObtenerIdUsuarioLogueado() ?? 0;
            if (!item.iCveUsuario.HasValue || item.iCveUsuario.Value == 0)
            {
                item.iCveUsuario = userId;
            }
            if (item.iCveUsuarioRegistro == 0) item.iCveUsuarioRegistro = userId;
            item.iCveUsuarioUltimaActualizacion = userId;

            return await HandleAsync(async () => await _service.Upsert(item), "Avisos/Upsert Exitoso");
        }

        [HttpDelete]
        [Route("Eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            return await HandleAsync(async () =>
            {
                var ok = await _service.Eliminar(id);
                if (!ok) throw new Exception("Aviso no encontrado");
                return true;
            }, "Avisos/Eliminar Exitoso");
        }

        [HttpPost]
        [Route("ConfirmarLectura/{id:int}")]
        public async Task<IActionResult> ConfirmarLectura(int id, [FromBody] AvisoConfirmarLecturaBodyDTO? body = null)
        {
            var userId = ObtenerIdUsuarioLogueado();
            if (!userId.HasValue || userId.Value < 0)
            {
                return BadRequest(new Utility.Response<bool> { status = false, msg = "Usuario no autenticado." });
            }

            return await HandleAsync(async () => await _service.ConfirmarLectura(id, userId.Value, body?.iRespuesta), "Avisos/ConfirmarLectura Exitoso");
        }

        [HttpGet]
        [Route("ConsultarConfirmaciones/{id:int}")]
        public async Task<IActionResult> ConsultarConfirmaciones(int id)
        {
            return await HandleAsync(async () => await _service.ConsultarConfirmaciones(id), "Avisos/ConsultarConfirmaciones Exitoso");
        }
    }
}
