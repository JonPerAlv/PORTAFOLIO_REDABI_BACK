using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;
using REDABI.API.Controllers;

namespace REDABI.API.Controllers.Tecnicos
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TecnicosCargaMasivaController : BaseApiController
    {
        private readonly ICargaMasivaService _cargaMasivaService;

        public TecnicosCargaMasivaController(ICargaMasivaService cargaMasivaService)
        {
            _cargaMasivaService = cargaMasivaService;
        }

        /// <summary>
        /// Validar registros de carga masiva
        /// </summary>
        [HttpPost]
        [Route("ValidarCargaMasiva")]
        public async Task<IActionResult> ValidarCargaMasiva([FromBody] List<TecnicoCargaMasivaDTO> registros)
        {
            return await HandleAsync(
                async () => await _cargaMasivaService.ValidarCargaMasiva(registros),
                "Validación completada exitosamente"
            );
        }

        /// <summary>
        /// Procesar carga masiva de técnicos
        /// </summary>
        [HttpPost]
        [Route("ProcesarCargaMasiva")]
        public async Task<IActionResult> ProcesarCargaMasiva([FromBody] CargaMasivaRequestDTO request)
        {
            return await HandleAsync(
                async () => await _cargaMasivaService.ProcesarCargaMasiva(request),
                "Carga masiva procesada exitosamente"
            );
        }
    }
}
