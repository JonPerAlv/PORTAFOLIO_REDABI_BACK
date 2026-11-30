using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using REDABI.BLL.Servicios.Contrato;
using REDABI.Utility;
using REDABI.API.Controllers;

namespace REDABI.API.Controllers.MIG
{
    [Route("api/[controller]")]
    [ApiController]
    public class MIGController : BaseApiController
    {
        private readonly IConfiguration _configuration;
        private readonly IMIGService _migService;

        public MIGController(IConfiguration configuration, IMIGService migService)
        {
            _configuration = configuration;
            _migService = migService;
        }

        /// <summary>
        /// Verifica que la API esté en línea
        /// </summary>
        [AllowAnonymous]
        [HttpGet]
        [Route("VerificarConexionAPI")]
        public IActionResult VerificarConexionAPI()
        {
            return Ok(new { status = true, msg = "API en línea", value = 1 });
        }

        /// <summary>
        /// Verifica que haya conexión a la base de datos
        /// </summary>
        [AllowAnonymous]
        [HttpGet]
        [Route("VerificarConexionBD")]
        public async Task<IActionResult> VerificarConexionBD()
        {
            try
            {
                using var conn = await ConnectionUtils.GetOpenConnection();
                // Si llega aquí, la conexión fue exitosa
                return Ok(new { status = true, msg = "Conexión BD exitosa", value = 1 });
            }
            catch (Exception ex)
            {
                return Ok(new { status = false, msg = $"Error de conexión BD: {ex.Message}", value = 0 });
            }
        }

       
    }
}
