using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;
using System;
using System.Threading.Tasks;

namespace REDABI.API.Controllers.Revision
{
    /// <summary>
    /// Técnicos de cada Coordinador de Zona: deciden a qué CZ le llega cada comunidad en la
    /// primera revisión. Operación reparte por técnico, no por municipio: un municipio puede tener
    /// técnicos de dos CZ. Vive sobre <see cref="IRevisionService"/> porque solo la revisión la usa;
    /// un técnico sin CZ deja sus comunidades esperando, de ahí el contador en la pantalla.
    /// </summary>
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador,0,6")]
    public class AsignacionController : BaseApiController
    {
        private readonly IRevisionService _revisionService;

        public AsignacionController(IRevisionService revisionService)
        {
            _revisionService = revisionService;
        }

        [HttpGet]
        [Route("TecnicosCZ")]
        public async Task<IActionResult> TecnicosCZ([FromQuery] int iCveEntidadFederativa)
        {
            return await HandleAsync(
                async () => await _revisionService.ObtenerTecnicosCZ(iCveEntidadFederativa),
                "Asignacion/TecnicosCZ Exitoso"
            );
        }

        [HttpPut]
        [Route("TecnicosCZ/{iCveUsuario:int}")]
        public async Task<IActionResult> GuardarTecnicosCZ(int iCveUsuario, [FromBody] REDABI_AsignacionGuardarDTO modelo)
        {
            return await HandleAsync(async () =>
            {
                var idUsuarioRegistro = ObtenerIdUsuarioLogueado() ?? throw new Exception("No se pudo identificar al usuario de la sesión.");
                return new { iTecnicos = await _revisionService.GuardarTecnicosCZ(iCveUsuario, modelo, idUsuarioRegistro) };
            }, "Asignacion/TecnicosCZ Exitoso");
        }
    }
}
