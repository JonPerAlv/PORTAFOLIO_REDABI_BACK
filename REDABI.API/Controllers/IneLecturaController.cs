using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Redabi.Curp.Contratos;
using Redabi.Curp.Modelo;
using System.Threading;
using System.Threading.Tasks;

namespace REDABI.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class IneLecturaController : BaseApiController
    {
        private readonly IIneDocumentReader _lector;
        private readonly IneOpciones _opciones;

        public IneLecturaController(IIneDocumentReader lector, IOptions<IneOpciones> opciones)
        {
            _lector = lector;
            _opciones = opciones.Value;
        }

        /// <summary>
        /// Analiza el reverso de una credencial para votar y devuelve el numero de
        /// identificacion, el nombre y la fecha de vencimiento.
        ///
        /// Devuelve una LISTA de credenciales: el archivo puede traer las dos caras en la
        /// misma hoja o mas de una credencial. Una lista vacia no es un error, significa
        /// que no se detecto ninguna legible.
        /// </summary>
        [HttpPost("Analizar")]
        public async Task<IActionResult> Analizar([FromForm] IFormFile file, CancellationToken ct)
        {
            return await HandleAsync(async () =>
            {
                if (file == null || file.Length == 0)
                {
                    throw new System.Exception("No se ha proporcionado ningún archivo.");
                }

                if (!file.FileName.EndsWith(".pdf", System.StringComparison.OrdinalIgnoreCase))
                {
                    throw new System.Exception("El archivo cargado debe ser un PDF.");
                }

                using var stream = file.OpenReadStream();
                return await _lector.LeerAsync(stream, ct);
            }, "Credencial analizada exitosamente");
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
