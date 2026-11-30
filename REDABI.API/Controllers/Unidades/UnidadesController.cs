using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;
using REDABI.API.Controllers;

namespace REDABI.API.Controllers.Unidades
{
    [Route("api/[controller]")]
    [Authorize]
    public class UnidadesController : BaseApiController
    {
        private readonly IUnidadesService _unidadesService;

        public UnidadesController(IUnidadesService unidadesService)
        {
            _unidadesService = unidadesService;
        }

        [HttpGet]
        [Route("Leer_CatEntidadFederativa")]
        public async Task<IActionResult> Leer_CatEntidadFederativa()
        {
            return await HandleAsync(async () => await _unidadesService.Leer_CatEntidadFederativa(), "Unidades/Leer_CatEntidadFederativa Exitoso");
        }

        [HttpGet]
        [Route("Leer_CatMunicipios/{iCveEntidadFederativa:int}")]
        public async Task<IActionResult> Leer_CatMunicipios(int iCveEntidadFederativa)
        {
            return await HandleAsync(async () => await _unidadesService.Leer_CatMunicipios(iCveEntidadFederativa), "Unidades/Leer_CatMunicipios Exitoso");
        }
    }
}
