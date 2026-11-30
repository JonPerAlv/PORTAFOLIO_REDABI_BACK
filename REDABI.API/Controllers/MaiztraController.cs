using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;
using System;
using System.Threading.Tasks;

namespace REDABI.API.Controllers
{
    /// <summary>
    /// La Maíztra: consulta de cifras agregadas del padrón para la bienvenida de Dirección General.
    /// Solo atiende a los roles 19 (APB-DG), 0 (administrador del sistema) y 22 (Consultivo),
    /// este último sin la pregunta libre. El candado va
    /// aquí y no en el menú porque el endpoint se puede llamar directo con cualquier token
    /// válido. El rechazo viaja dentro del envoltorio (<c>status:false</c>, <c>SIN_PERMISO</c>)
    /// y no como 403: el front solo revisa <c>res.status</c>.
    /// </summary>
    [Route("api/[controller]")]
    [Authorize]
    public class MaiztraController : BaseApiController
    {
        private readonly IMaiztraService _service;

        public MaiztraController(IMaiztraService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("FichaGira")]
        public async Task<IActionResult> FichaGira(
            [FromQuery] int iCveEntidadFederativa,
            [FromQuery] int iCveMunicipio,
            [FromQuery] string? cCveLocalidad,
            [FromQuery] int iRadioKm = 10)
        {
            return await HandleAsync(async () =>
            {
                ValidarRol();
                return await _service.FichaGira(iCveEntidadFederativa, iCveMunicipio, cCveLocalidad, iRadioKm);
            }, "Maiztra/FichaGira Exitoso");
        }

        [HttpGet]
        [Route("Resumen")]
        public async Task<IActionResult> Resumen(
            [FromQuery] int? iCveEntidadFederativa = null,
            [FromQuery] int? iCveMunicipio = null)
        {
            return await HandleAsync(async () =>
            {
                ValidarRol();
                return await _service.Resumen(iCveEntidadFederativa, iCveMunicipio);
            }, "Maiztra/Resumen Exitoso");
        }

        [HttpGet]
        [Route("Territorios")]
        public async Task<IActionResult> Territorios(
            [FromQuery] int? iCveEntidadFederativa = null,
            [FromQuery] int? iCveMunicipio = null)
        {
            return await HandleAsync(async () =>
            {
                ValidarRol();
                return await _service.Territorios(iCveEntidadFederativa, iCveMunicipio);
            }, "Maiztra/Territorios Exitoso");
        }

        /// <summary>
        /// Pregunta libre con el modelo (rama de demostración). El usuario sale del token, no
        /// del cuerpo: una conversación solo la puede seguir quien la abrió.
        /// </summary>
        [HttpPost]
        [Route("Conversar")]
        public async Task<IActionResult> Conversar([FromBody] REDABI_MaiztraConversarDTO pregunta)
        {
            return await HandleAsync(async () =>
            {
                ValidarRol(preguntaLibre: true);
                return await _service.Conversar(IdUsuarioDelToken(), pregunta);
            }, "Maiztra/Conversar Exitoso");
        }

        /// <summary>
        /// El token trae dos <c>nameidentifier</c>: el <c>sub</c> (nombre de usuario, que el
        /// handler JWT mapea a ese tipo) y el id numérico. <c>ObtenerIdUsuarioLogueado</c> toma
        /// el primero y siempre devuelve null; aquí se busca el que sí es entero.
        /// </summary>
        private int IdUsuarioDelToken()
        {
            foreach (var c in User.FindAll(System.Security.Claims.ClaimTypes.NameIdentifier))
                if (int.TryParse(c.Value, out var id)) return id;
            throw new UnauthorizedAccessException("SIN_PERMISO");
        }

        /// <summary>
        /// Lee el rol igual que <c>ResolverAmbitoTerritorial</c>: el claim <c>iCveRol</c> y, si
        /// no viene, <c>ClaimTypes.Role</c>. Consultivo (22) ve las cifras y la ficha de gira, pero
        /// no la pregunta libre: esa la paga la llave del autor y es solo de APB-DG.
        /// </summary>
        private void ValidarRol(bool preguntaLibre = false)
        {
            var rol = User.FindFirst("iCveRol")?.Value
                      ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            if (rol != "19" && rol != "0" && (preguntaLibre || rol != "22"))
                throw new UnauthorizedAccessException("SIN_PERMISO");
        }
    }
}
