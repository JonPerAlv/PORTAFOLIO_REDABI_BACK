using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using REDABI.BLL.Servicios.Contrato;
using REDABI.Model.DTO;
using System;
using System.IO;
using System.Threading.Tasks;

namespace REDABI.API.Controllers.SeguimientoVegetativo
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SeguimientoVegetativoController : BaseApiController
    {
        private readonly ISeguimientoVegetativoService _seguimientoService;

        public SeguimientoVegetativoController(ISeguimientoVegetativoService seguimientoService)
        {
            _seguimientoService = seguimientoService;
        }

        [HttpGet]
        [Route("ListarEtapasFenologicas")]
        public async Task<IActionResult> ListarEtapasFenologicas()
        {
            return await HandleAsync(
                async () => await _seguimientoService.ListarEtapasFenologicas(), 
                "ListarEtapasFenologicas Exitoso"
            );
        }

        [HttpGet]
        [Route("ListarPorComunidad/{iCveComunidad}")]
        public async Task<IActionResult> ListarPorComunidad(int iCveComunidad)
        {
            return await HandleAsync(
                async () => await _seguimientoService.ListarPorComunidad(iCveComunidad), 
                "ListarPorComunidad Exitoso"
            );
        }

        [HttpGet]
        [Route("ListarPorProductor/{iCveProductor}")]
        public async Task<IActionResult> ListarPorProductor(int iCveProductor)
        {
            return await HandleAsync(
                async () => await _seguimientoService.ListarPorProductor(iCveProductor), 
                "ListarPorProductor Exitoso"
            );
        }

        [HttpPost]
        [Route("RegistrarAvance")]
        public async Task<IActionResult> RegistrarAvance(
            [FromForm] IFormFile? foto,
            [FromForm] int iCveComunidad,
            [FromForm] int? iCveProductor,
            [FromForm] int iCveEtapaFenologica,
            [FromForm] string cObservacionesAgronomicas,
            [FromForm] string? cCoordenadasGPS,
            [FromForm] DateTime dFechaVisita,
            [FromForm] int iCveUsuarioRegistro)
        {
            return await HandleAsync(async () =>
            {
                var dto = new InsertarSeguimientoVegetativoDTO
                {
                    iCveComunidad = iCveComunidad,
                    iCveProductor = iCveProductor,
                    iCveEtapaFenologica = iCveEtapaFenologica,
                    cObservacionesAgronomicas = cObservacionesAgronomicas,
                    cCoordenadasGPS = cCoordenadasGPS,
                    dFechaVisita = dFechaVisita,
                    iCveUsuarioRegistro = ObtenerIdUsuarioActual() ?? iCveUsuarioRegistro
                };

                return await _seguimientoService.RegistrarAvance(dto, foto);
            }, "RegistrarAvance Exitoso");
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

                string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "Seguimiento");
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
    }
}
