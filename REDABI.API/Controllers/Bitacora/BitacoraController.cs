using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using REDABI.BLL.Servicios.Contrato;
using REDABI.Model.DTO;
using System;
using System.IO;
using System.Threading.Tasks;

namespace REDABI.API.Controllers.Bitacora
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BitacoraController : BaseApiController
    {
        private readonly IBitacoraService _bitacoraService;

        public BitacoraController(IBitacoraService bitacoraService)
        {
            _bitacoraService = bitacoraService;
        }

        [HttpGet]
        [Route("ListarTiposActividad")]
        public async Task<IActionResult> ListarTiposActividad()
        {
            return await HandleAsync(
                async () => await _bitacoraService.ListarTiposActividad(), 
                "ListarTiposActividad Exitoso"
            );
        }

        [HttpGet]
        [Route("ListarBitacoras")]
        public async Task<IActionResult> ListarBitacoras(
            [FromQuery] int? iCveEntidadFederativa,
            [FromQuery] int? iCveMunicipio,
            [FromQuery] int? iCveTecnico,
            [FromQuery] int? iCveComunidad,
            [FromQuery] int? iCveTipoActividad,
            [FromQuery] DateTime? fechaInicio,
            [FromQuery] DateTime? fechaFin)
        {
            var (entidadEfectiva, tecnicoEfectivo, _) = ResolverAmbitoTerritorial(iCveEntidadFederativa, iCveTecnico);
            return await HandleAsync(async () => 
                await _bitacoraService.ListarBitacoras(entidadEfectiva, iCveMunicipio, tecnicoEfectivo, iCveComunidad, iCveTipoActividad, fechaInicio, fechaFin), 
                "ListarBitacoras Exitoso"
            );
        }

        [HttpPost]
        [Route("ValidarBitacora")]
        public async Task<IActionResult> ValidarBitacora([FromBody] ValidarBitacoraDTO dto)
        {
            return await HandleAsync(
                async () => await _bitacoraService.ValidarBitacora(dto, ObtenerIdUsuarioActual()), 
                "ValidarBitacora Exitoso"
            );
        }

        [HttpGet]
        [Route("ExportarExcel")]
        public async Task<IActionResult> ExportarExcel(
            [FromQuery] int? iCveEntidadFederativa,
            [FromQuery] int? iCveMunicipio,
            [FromQuery] int? iCveTecnico,
            [FromQuery] int? iCveComunidad,
            [FromQuery] int? iCveTipoActividad,
            [FromQuery] DateTime? fechaInicio,
            [FromQuery] DateTime? fechaFin)
        {
            try
            {
                var (entidadEfectiva, tecnicoEfectivo, _) = ResolverAmbitoTerritorial(iCveEntidadFederativa, iCveTecnico);
                byte[] buffer = await _bitacoraService.ExportarCsv(entidadEfectiva, iCveMunicipio, tecnicoEfectivo, iCveComunidad, iCveTipoActividad, fechaInicio, fechaFin);
                return File(buffer, "text/csv", $"Concentrado_Bitacoras_{DateTime.Now:yyyyMMdd}.csv");
            }
            catch (Exception ex)
            {
                return BadRequest(new { status = false, msg = ex.Message });
            }
        }

        [HttpPost]
        [Route("RegistrarActividad")]
        public async Task<IActionResult> RegistrarActividad(
            [FromForm] IFormFile? foto,
            [FromForm] int iCveTecnico,
            [FromForm] int iCveComunidad,
            [FromForm] int iCveTipoActividad,
            [FromForm] string cDescripcionActividad,
            [FromForm] int iConteoHombres,
            [FromForm] int iConteoMujeres,
            [FromForm] string? cCoordenadasGPS,
            [FromForm] DateTime dFechaActividad,
            [FromForm] int iCveUsuarioRegistro)
        {
            return await HandleAsync(async () =>
            {
                var dto = new InsertarBitacoraDTO
                {
                    iCveTecnico = iCveTecnico,
                    iCveComunidad = iCveComunidad,
                    iCveTipoActividad = iCveTipoActividad,
                    cDescripcionActividad = cDescripcionActividad,
                    iConteoHombres = iConteoHombres,
                    iConteoMujeres = iConteoMujeres,
                    cCoordenadasGPS = cCoordenadasGPS,
                    dFechaActividad = dFechaActividad
                };

                int idUsuarioRegistro = ObtenerIdUsuarioActual() ?? iCveUsuarioRegistro;
                return await _bitacoraService.RegistrarActividad(dto, foto, idUsuarioRegistro);
            }, "RegistrarActividad Exitoso");
        }

        [HttpGet]
        [Route("VerFoto/{*fileName}")]
        public IActionResult VerFoto(string fileName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fileName)) return NotFound();
                string safeFileName = Path.GetFileName(fileName);
                if (string.IsNullOrEmpty(safeFileName)) return NotFound();

                string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "Bitacora");
                string fullPath = Path.Combine(uploadFolder, safeFileName);

                if (!Path.GetFullPath(fullPath).StartsWith(Path.GetFullPath(uploadFolder), StringComparison.OrdinalIgnoreCase))
                    return BadRequest();

                if (!System.IO.File.Exists(fullPath))
                {
                    string wwwroot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                    string altPath = Path.Combine(wwwroot, safeFileName);
                    if (System.IO.File.Exists(altPath))
                        fullPath = altPath;
                    else
                        return NotFound();
                }

                byte[] bytes = System.IO.File.ReadAllBytes(fullPath);
                string contentType = safeFileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? "image/png" : "image/jpeg";

                return File(bytes, contentType);
            }
            catch
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("DescargarFichaPdf/{iCveBitacora}")]
        public async Task<IActionResult> DescargarFichaPdf(int iCveBitacora)
        {
            try
            {
                var (entidadFiltro, tecnicoFiltro, esNC) = ResolverAmbitoTerritorial();
                byte[] pdfBytes = await _bitacoraService.DescargarFichaPdf(iCveBitacora, entidadFiltro, tecnicoFiltro, esNC);
                return File(pdfBytes, "application/pdf", $"Ficha_Bitacora_{iCveBitacora:D5}.pdf");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { status = false, msg = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { status = false, msg = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { status = false, msg = ex.Message });
            }
        }
    }
}
