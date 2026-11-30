using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.API.Controllers;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.API.Controllers.Reportes
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]  // ✅ Requerir autenticación

    public class ReporteController : BaseApiController
    {
        private readonly IReporteService _reporteService;

        public ReporteController(IReporteService reporteService)
        {
            _reporteService = reporteService;
        }

        [HttpGet("Lista")]
        public async Task<IActionResult> Lista()
        {
            return await HandleAsync(async () => await _reporteService.GetReportesAsync(), "Lista de reportes obtenida");
        }

        [HttpGet("ListaCompartidos")]
        public async Task<IActionResult> ListaCompartidos()
        {
            return await HandleAsync(async () => await _reporteService.GetReportesCompartidosAsync(), "Lista de reportes compartidos obtenida");
        }

        [HttpGet("Ejecutar")]
        public async Task<IActionResult> Ejecutar(string cSP, [FromQuery] int? iCveEntidadFederativa = null)
        {
            var (entidadEfectiva, _, _) = ResolverAmbitoTerritorial(iCveEntidadFederativa);
            return await HandleAsync(async () => await _reporteService.ExecuteReportAsync(cSP, entidadEfectiva), "Reporte ejecutado correctamente");
        }

        [HttpGet("ExportarCSV")]
        public async Task<IActionResult> ExportarCSV(string cSP, [FromQuery] int? iCveEntidadFederativa = null, [FromQuery] int? iCveTecnico = null, [FromQuery] int? iCveMunicipio = null, [FromQuery] string? cCveComunidad = null, [FromQuery] int? bExpedienteCompleto = null)
        {
            var (entidadEfectiva, tecnicoEfectivo, esNC) = ResolverAmbitoTerritorial(iCveEntidadFederativa, iCveTecnico);
            bool enmascarar = !esNC;
            var bytes = await _reporteService.ExportarReporteCsvBytesAsync(cSP, entidadEfectiva, tecnicoEfectivo, iCveMunicipio, cCveComunidad, bExpedienteCompleto, enmascarar);
            // Auditoría del evento de exportación confidencial
            try
            {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                await conn.OpenAsync();
                var auditParams = new Dapper.DynamicParameters();
                auditParams.Add("@iCveUsuario", ObtenerIdUsuarioActual());
                auditParams.Add("@cTabla", cSP);
                auditParams.Add("@cOperacion", "EXPORT_CSV");
                auditParams.Add("@cIP", HttpContext.Connection.RemoteIpAddress?.ToString());
                auditParams.Add("@cUserAgent", Request.Headers["User-Agent"].ToString());
                await Dapper.SqlMapper.ExecuteAsync(conn, "dbo.SYS_Auditoria_Registrar", auditParams, commandType: System.Data.CommandType.StoredProcedure);
            }
            catch { }

            string fileName = $"Reporte_{cSP}_{System.DateTime.Now:yyyyMMdd_HHmmss}.csv";
            return File(bytes, "text/csv;charset=utf-8", fileName);
        }
    }
}
