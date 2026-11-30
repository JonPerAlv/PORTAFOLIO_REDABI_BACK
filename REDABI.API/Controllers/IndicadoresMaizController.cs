using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;
using System;
using System.IO;
using System.Threading.Tasks;

namespace REDABI.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class IndicadoresMaizController : BaseApiController
    {
        private readonly IIndicadoresMaizService _service;

        public IndicadoresMaizController(IIndicadoresMaizService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("Catalogos")]
        public async Task<IActionResult> Catalogos([FromQuery] bool bSoloActivos = true)
        {
            return await HandleAsync(
                async () => await _service.ObtenerCatalogos(bSoloActivos),
                "IndicadoresMaiz/Catalogos Exitoso");
        }

        [HttpGet]
        [Route("Modulos")]
        public async Task<IActionResult> Modulos([FromQuery] int? iCveCiclo = null)
        {
            int idUsuario = ObtenerIdUsuarioLogueado() ?? throw new UnauthorizedAccessException("Usuario no autenticado.");
            return await HandleAsync(
                async () => await _service.ListarModulos(idUsuario, iCveCiclo),
                "IndicadoresMaiz/Modulos Exitoso");
        }

        [HttpGet]
        [Route("Instrumento/{iCveParcela:int}")]
        public async Task<IActionResult> Instrumento(int iCveParcela, [FromQuery] int? iCveCiclo = null)
        {
            int idUsuario = ObtenerIdUsuarioLogueado() ?? throw new UnauthorizedAccessException("Usuario no autenticado.");
            return await HandleAsync(
                async () => await _service.ObtenerInstrumento(iCveParcela, iCveCiclo, idUsuario),
                "IndicadoresMaiz/Instrumento Exitoso");
        }

        [HttpPut]
        [Route("Guardar/{iCveInstrumento:int}")]
        public async Task<IActionResult> Guardar(int iCveInstrumento, [FromBody] IMInstrumentoDTO dto)
        {
            int idUsuario = ObtenerIdUsuarioLogueado() ?? throw new UnauthorizedAccessException("Usuario no autenticado.");
            return await HandleAsync(
                async () => await _service.GuardarInstrumento(iCveInstrumento, idUsuario, dto),
                "IndicadoresMaiz/Guardar Exitoso");
        }

        [HttpPut]
        [Route("Finalizar/{iCveInstrumento:int}")]
        public async Task<IActionResult> Finalizar(int iCveInstrumento)
        {
            int idUsuario = ObtenerIdUsuarioLogueado() ?? throw new UnauthorizedAccessException("Usuario no autenticado.");
            return await HandleAsync(
                async () => await _service.FinalizarInstrumento(iCveInstrumento, idUsuario),
                "IndicadoresMaiz/Finalizar Exitoso");
        }

        [HttpPut]
        [Route("Reabrir/{iCveInstrumento:int}")]
        public async Task<IActionResult> Reabrir(int iCveInstrumento)
        {
            int idUsuario = ObtenerIdUsuarioLogueado() ?? throw new UnauthorizedAccessException("Usuario no autenticado.");
            return await HandleAsync(
                async () => await _service.ReabrirInstrumento(iCveInstrumento, idUsuario),
                "IndicadoresMaiz/Reabrir Exitoso");
        }

        [HttpPost]
        [Route("Foto/{iCveInstrumento:int}")]
        [RequestSizeLimit(12_000_000)]
        public async Task<IActionResult> SubirFoto(int iCveInstrumento, IFormFile file)
        {
            int idUsuario = ObtenerIdUsuarioLogueado() ?? throw new UnauthorizedAccessException("Usuario no autenticado.");
            return await HandleAsync(
                async () => await _service.SubirFoto(iCveInstrumento, idUsuario, file),
                "IndicadoresMaiz/Foto Exitoso");
        }

        [HttpGet]
        [Route("Foto/{iCveInstrumento:int}")]
        public async Task<IActionResult> DescargarFoto(int iCveInstrumento)
        {
            int idUsuario = ObtenerIdUsuarioLogueado() ?? throw new UnauthorizedAccessException("Usuario no autenticado.");
            try
            {
                var (stream, contentType, fileName) = await _service.DescargarFoto(iCveInstrumento, idUsuario);
                return File(stream, contentType, fileName);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { status = false, msg = ex.Message });
            }
            catch (FileNotFoundException ex)
            {
                return NotFound(new { status = false, msg = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = false, msg = ex.Message });
            }
        }
    }
}
