using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.API.Controllers;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;

namespace REDABI.API.Controllers.ModulosInnovacion
{
    [Route("api/[controller]")]
    [Authorize]
    public class ModulosInnovacionController : BaseApiController
    {
        private readonly IModulosInnovacionService _service;

        public ModulosInnovacionController(IModulosInnovacionService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("ListaPorComunidad/{iCveComunidad:int}")]
        public async Task<IActionResult> ListaPorComunidad(int iCveComunidad)
        {
            return await HandleAsync(async () => await _service.ListaPorComunidad(iCveComunidad), "ModulosInnovacion/ListaPorComunidad Exitoso");
        }

        [HttpGet]
        [Route("Detalle/{id:int}")]
        public async Task<IActionResult> Detalle(int id)
        {
            return await HandleAsync(async () => await _service.Detalle(id), "ModulosInnovacion/Detalle Exitoso");
        }

        [HttpPost]
        [Route("Crear")]
        public async Task<IActionResult> Crear([FromBody] REDABI_ModulosInnovacionDTO item)
        {
            return await HandleAsync(async () => await _service.Crear(item), "ModulosInnovacion/Crear Exitoso");
        }

        [HttpPut]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] REDABI_ModulosInnovacionDTO item)
        {
            return await HandleAsync(async () =>
            {
                var ok = await _service.Editar(item);
                if (!ok) throw new Exception("Módulo no encontrado");
                return true;
            }, "ModulosInnovacion/Editar Exitoso");
        }

        [HttpDelete]
        [Route("Eliminar/{id:int}/{usuarioBaja:int}")]
        public async Task<IActionResult> Eliminar(int id, int usuarioBaja)
        {
            return await HandleAsync(async () =>
            {
                var ok = await _service.Eliminar(id, usuarioBaja);
                if (!ok) throw new Exception("Módulo no encontrado");
                return true;
            }, "ModulosInnovacion/Eliminar Exitoso");
        }
    }
}
