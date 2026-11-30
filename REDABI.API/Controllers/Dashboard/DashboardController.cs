using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.BLL.Servicios.Contrato;
using REDABI.API.Controllers;

namespace REDABI.API.Controllers.Dashboard
{
    [Authorize]
    [Route("api/[controller]")]
    public class DashboardController : BaseApiController
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        [Route("ObtenerDashboardGeneral")]
        public async Task<IActionResult> ObtenerDashboardGeneral([FromQuery] int? iCveEntidadFederativa = null)
        {
            var (entidadEfectiva, _, _) = ResolverAmbitoTerritorial(iCveEntidadFederativa);
            return await HandleAsync(
                async () => await _dashboardService.ObtenerDashboardGeneral(entidadEfectiva), 
                "Dashboard/ObtenerDashboardGeneral Exitoso"
            );
        }

        [HttpGet]
        [Route("ObtenerDashboardDetalle")]
        public async Task<IActionResult> ObtenerDashboardDetalle([FromQuery] int? iCveEntidadFederativa = null)
        {
            var (entidadEfectiva, _, _) = ResolverAmbitoTerritorial(iCveEntidadFederativa);
            return await HandleAsync(
                async () => await _dashboardService.ObtenerDashboardDetalle(entidadEfectiva), 
                "Dashboard/ObtenerDashboardDetalle Exitoso"
            );
        }

        [HttpGet]
        [Route("ObtenerDashboardDetalleTecnicos")]
        public async Task<IActionResult> ObtenerDashboardDetalleTecnicos([FromQuery] int? iCveEntidadFederativa = null)
        {
            var (entidadEfectiva, _, _) = ResolverAmbitoTerritorial(iCveEntidadFederativa);
            return await HandleAsync(
                async () => await _dashboardService.ObtenerDashboardDetalleTecnicos(entidadEfectiva ?? 0), 
                "Dashboard/ObtenerDashboardDetalleTecnicos Exitoso"
            );
        }

        [HttpGet]
        [Route("ObtenerConteosDashboardNC")]
        [Authorize(Roles = "Administrador,0,6,3,4,9,10,11")]
        public async Task<IActionResult> ObtenerConteosDashboardNC()
        {
            return await HandleAsync(
                async () => await _dashboardService.ObtenerConteosDashboardNC(), 
                "Dashboard/ObtenerConteosDashboardNC Exitoso"
            );
        }

        // Fuera técnico (1, 8) y CZ (20): los reportes traen CURP y teléfonos de todo el estado.
        private const string RolesInicioCoordinacion = "Administrador,0,2,3,4,6,9,10,11,12,13,14,19,21,23";

        [HttpGet]
        [Route("ObtenerConteosReportes")]
        [Authorize(Roles = RolesInicioCoordinacion)]
        public async Task<IActionResult> ObtenerConteosReportes([FromQuery] int? iCveEntidadFederativa = null)
        {
            var (entidadEfectiva, _, _) = ResolverAmbitoTerritorial(iCveEntidadFederativa);
            return await HandleAsync(
                async () => await _dashboardService.ObtenerConteosReportes(entidadEfectiva),
                "Dashboard/ObtenerConteosReportes Exitoso"
            );
        }

        [HttpGet]
        [Route("Reporte/{cReporte}")]
        [Authorize(Roles = RolesInicioCoordinacion)]
        public async Task<IActionResult> Reporte(string cReporte, [FromQuery] int? iCveEntidadFederativa = null)
        {
            var (entidadEfectiva, _, _) = ResolverAmbitoTerritorial(iCveEntidadFederativa);
            return await HandleAsync(
                async () => await _dashboardService.ObtenerReporte(cReporte, entidadEfectiva),
                "Dashboard/Reporte Exitoso"
            );
        }
    }
}
