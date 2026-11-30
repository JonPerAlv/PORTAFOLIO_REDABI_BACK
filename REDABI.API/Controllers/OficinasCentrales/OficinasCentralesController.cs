using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.BLL.Servicios.Contrato;
using System;
using System.Threading.Tasks;

namespace REDABI.API.Controllers.OficinasCentrales
{
    /// <summary>
    /// Seguimiento de Oficinas Centrales sobre el corte diario. Todo es lectura salvo Actualizar, que recalcula
    /// el corte de hoy. Entran 23, Coordinación Estatal (2) y Especialista en datos (12). El estado sale siempre
    /// de ResolverAmbitoTerritorial: con estado en el token queda fijo al suyo aunque mande otro; el 23 sin
    /// estado (y Admin) elige o ve el país.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    public class OficinasCentralesController : BaseApiController
    {
        private const string RolesOficinasCentrales = "Administrador,0,2,12,23";

        private readonly IOficinasCentralesService _oficinasCentralesService;

        public OficinasCentralesController(IOficinasCentralesService oficinasCentralesService)
        {
            _oficinasCentralesService = oficinasCentralesService;
        }

        private int? EntidadEfectiva(int? iCveEntidadFederativa)
        {
            return ResolverAmbitoTerritorial(iCveEntidadFederativa).EntidadEfectiva;
        }

        [HttpGet]
        [Route("Resumen")]
        [Authorize(Roles = RolesOficinasCentrales)]
        public async Task<IActionResult> Resumen([FromQuery] int? iCveEntidadFederativa = null)
        {
            var entidad = EntidadEfectiva(iCveEntidadFederativa);
            return await HandleAsync(
                async () => await _oficinasCentralesService.ObtenerResumen(entidad),
                "OficinasCentrales/Resumen Exitoso"
            );
        }

        [HttpGet]
        [Route("Tendencia")]
        [Authorize(Roles = RolesOficinasCentrales)]
        public async Task<IActionResult> Tendencia([FromQuery] int? iCveEntidadFederativa = null, [FromQuery] int iDias = 7)
        {
            var entidad = EntidadEfectiva(iCveEntidadFederativa);
            return await HandleAsync(
                async () => await _oficinasCentralesService.ObtenerTendencia(entidad, iDias),
                "OficinasCentrales/Tendencia Exitoso"
            );
        }

        [HttpGet]
        [Route("Embudo")]
        [Authorize(Roles = RolesOficinasCentrales)]
        public async Task<IActionResult> Embudo([FromQuery] int? iCveEntidadFederativa = null)
        {
            var entidad = EntidadEfectiva(iCveEntidadFederativa);
            return await HandleAsync(
                async () => await _oficinasCentralesService.ObtenerEmbudo(entidad),
                "OficinasCentrales/Embudo Exitoso"
            );
        }

        [HttpGet]
        [Route("Tecnicos")]
        [Authorize(Roles = RolesOficinasCentrales)]
        public async Task<IActionResult> Tecnicos([FromQuery] int? iCveEntidadFederativa = null, [FromQuery] int iPagina = 1,
            [FromQuery] int iTamPagina = 50, [FromQuery] string? cBusqueda = null, [FromQuery] string? cGrupoAvance = null,
            [FromQuery] string? cNivelActividad = null, [FromQuery] string? cOrden = null)
        {
            var entidad = EntidadEfectiva(iCveEntidadFederativa);
            return await HandleAsync(
                async () => await _oficinasCentralesService.ObtenerTecnicos(entidad, iPagina, iTamPagina, cBusqueda, cGrupoAvance, cNivelActividad, cOrden),
                "OficinasCentrales/Tecnicos Exitoso"
            );
        }

        [HttpGet]
        [Route("TecnicosDistribucion")]
        [Authorize(Roles = RolesOficinasCentrales)]
        public async Task<IActionResult> TecnicosDistribucion([FromQuery] int? iCveEntidadFederativa = null)
        {
            var entidad = EntidadEfectiva(iCveEntidadFederativa);
            return await HandleAsync(
                async () => await _oficinasCentralesService.ObtenerTecnicosDistribucion(entidad),
                "OficinasCentrales/TecnicosDistribucion Exitoso"
            );
        }

        [HttpGet]
        [Route("RevisionesEtapas")]
        [Authorize(Roles = RolesOficinasCentrales)]
        public async Task<IActionResult> RevisionesEtapas([FromQuery] int? iCveEntidadFederativa = null)
        {
            var entidad = EntidadEfectiva(iCveEntidadFederativa);
            return await HandleAsync(
                async () => await _oficinasCentralesService.ObtenerRevisionesEtapas(entidad),
                "OficinasCentrales/RevisionesEtapas Exitoso"
            );
        }

        [HttpGet]
        [Route("EnCorreccion")]
        [Authorize(Roles = RolesOficinasCentrales)]
        public async Task<IActionResult> EnCorreccion([FromQuery] int? iCveEntidadFederativa = null)
        {
            var entidad = EntidadEfectiva(iCveEntidadFederativa);
            return await HandleAsync(
                async () => await _oficinasCentralesService.ObtenerEnCorreccion(entidad),
                "OficinasCentrales/EnCorreccion Exitoso"
            );
        }

        // Umbrales nacionales y metas de todos los estados: no dependen del alcance.
        [HttpGet]
        [Route("Config")]
        [Authorize(Roles = RolesOficinasCentrales)]
        public async Task<IActionResult> Config()
        {
            return await HandleAsync(
                async () => await _oficinasCentralesService.ObtenerConfig(),
                "OficinasCentrales/Config Exitoso"
            );
        }

        [HttpPost]
        [Route("Actualizar/{iCveEntidadFederativa:int?}")]
        [Authorize(Roles = RolesOficinasCentrales)]
        public async Task<IActionResult> Actualizar(int? iCveEntidadFederativa = null)
        {
            var entidad = EntidadEfectiva(iCveEntidadFederativa);
            return await HandleAsync(
                async () => await _oficinasCentralesService.Actualizar(entidad,
                    ObtenerIdUsuarioLogueado() ?? throw new Exception("No se pudo identificar al usuario de la sesión.")),
                "OficinasCentrales/Actualizar Exitoso"
            );
        }
    }
}
