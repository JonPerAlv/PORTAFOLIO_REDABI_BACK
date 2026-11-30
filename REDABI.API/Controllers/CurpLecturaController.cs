using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Redabi.Curp;
using Redabi.Curp.Contratos;
using Redabi.Curp.Modelo;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace REDABI.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CurpLecturaController : BaseApiController
    {
        private readonly ICurpDocumentReader _lector;
        private readonly CurpOpciones _opciones;

        public CurpLecturaController(ICurpDocumentReader lector, IOptions<CurpOpciones> opciones)
        {
            _lector = lector;
            _opciones = opciones.Value;
        }

        [HttpPost("Analizar")]
        public async Task<IActionResult> Analizar(IFormFile archivo, CancellationToken ct)
        {
            return await HandleAsync(async () =>
            {
                if (archivo == null || archivo.Length == 0)
                {
                    throw new System.Exception("No se ha proporcionado ningún archivo PDF.");
                }

                if (!archivo.FileName.EndsWith(".pdf", System.StringComparison.OrdinalIgnoreCase))
                {
                    throw new System.Exception("El archivo cargado debe ser una constancia de CURP en formato PDF.");
                }

                // Límite de seguridad: máximo 15 MB por documento para evitar agotamiento de memoria
                if (archivo.Length > 15 * 1024 * 1024)
                {
                    throw new System.Exception("El archivo excede el tamaño máximo permitido de 15 MB.");
                }

                using var stream = archivo.OpenReadStream();
                return await _lector.LeerAsync(stream, ct);
            }, "Constancia de CURP analizada exitosamente");
        }

        [HttpGet("Configuracion")]
        public async Task<IActionResult> ObtenerConfiguracion()
        {
            return await HandleAsync(async () =>
            {
                return await Task.FromResult(new
                {
                    confianzaCampoAlta = _opciones.Umbrales.ConfianzaCampoAlta,
                    confianzaCampoMedia = _opciones.Umbrales.ConfianzaCampoMedia,
                    tamanoMaximoBytes = _opciones.Entrada.TamanoMaximoBytes,
                    paginasMaximas = _opciones.Entrada.PaginasMaximas,
                    duracionEstimadaSegundos = _opciones.Salida.DuracionEstimadaSegundos
                });
            }, "Configuración obtenida correctamente");
        }
    }
}
