using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using REDABI.API.Controllers;

namespace REDABI.API.Controllers.Usuarios
{
    [Route("api/[controller]")]
    [Authorize]
    public class UsuarioController : BaseApiController
    {
        private readonly IConfiguration _config;
        private readonly IUsuarioService _usuarioService;
        private readonly string? _secretKey;

        public UsuarioController(IUsuarioService usuarioService,
                                 IConfiguration config)
        {
            _usuarioService = usuarioService;
            _secretKey = config.GetSection("settings").GetSection("secretkey").ToString();
            _config = config;
        }

        [HttpGet]
        [Route("Detalle/{iCveUsuario:int}")]
        public async Task<IActionResult> Detalle(int iCveUsuario)
        {
            return await HandleAsync(async () => await _usuarioService.Detalle(iCveUsuario), "Usuario/Detalle Exitoso");
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("IniciarSesion")]
        public async Task<IActionResult> IniciarSesion([FromBody] MIG_UsuariosLoginDTO login)
        {
            try
            {
                var usuarioLogeado = await _usuarioService._IniciarSesion(login, _config);

                if (usuarioLogeado != null)
                {
                    return ResponseHelper.GetSuccessResponse(usuarioLogeado, "Login exitoso");
                }
                else
                {
                    return ResponseHelper.GetErrorValidacion("Usuario o contraseña incorrecto");
                }
            }
            catch (Exception ex)
            {
                return ResponseHelper.GetErrorResponse(ex);
            }
        }

        [HttpGet]
        [Route("LeerPermisos/{iCveUsuario:int}")]
        public async Task<IActionResult> LeerPermisos(int iCveUsuario)
        {
            return await HandleAsync(async () => await _usuarioService.Detalle(iCveUsuario), "Usuario/LeerPermisos Exitoso");
        }

        [HttpGet]
        [Route("LeerRolPermisos/{iCveRol:int}")]
        public async Task<IActionResult> LeerRolPermisos(int iCveRol)
        {
            return await HandleAsync(async () => await _usuarioService.LeerRolPermisos(iCveRol), "Usuario/LeerRolPermisos Exitoso");
        }

        [HttpPost]
        [Route("RenewToken")]
        [Authorize]
        public async Task<IActionResult> RenewToken([FromBody] MIG_UsuariosAccesoDTO sesion)
        {
            try
            {
                // Extraer el usuario autenticado desde el token para evitar suplantación (Oficio ALIMENTACIÓN/UAF/GS/569/2026, punto 1)
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int tokenUserId))
                {
                    sesion.iCveUsuario = tokenUserId;
                }

                var tokenRenew = await _usuarioService._RenewToken(sesion, _config);

                if (tokenRenew != null)
                {
                    return ResponseHelper.GetSuccessResponse(tokenRenew, "_RenewToken exitoso");
                }
                else
                {
                    return ResponseHelper.GetErrorValidacion("tokenRenew incorrecto");
                }
            }
            catch (Exception ex)
            {
                return ResponseHelper.GetErrorResponse(ex);
            }
        }

        // 
        [HttpPut]
        [Route("RestartUsuariosPass")]
        [Authorize(Roles = "Administrador,0")]
        public async Task<IActionResult> RestartUsuariosPass()
        {
            return await HandleAsync(async () =>
            {
                await _usuarioService.RestartUsuariosPass();
                return (object)true;
            }, "Usuario/RestartUsuariosPass Exitoso");
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("ValidarToken")]
        public async Task<IActionResult> ValidarToken([FromQuery] string token)
        {
            return await HandleAsync(async () => await this._usuarioService.ValidarToken(token, _config), "Usuario/ValidarToken Exitoso");
        }


        [Authorize]
        [HttpPut]
        [Route("cambiarPassword")]
        public async Task<IActionResult> cambiarPassword([FromBody] CambioPasswordDTO usuario)
        {
            return await HandleAsync(async () =>
            {
                await _usuarioService.cambiarPassword(usuario);
                return (object)true;
            }, "Usuario/cambiarPassword Exitoso");
        }


        [HttpPost]
        [Route("MIG_Usuario_EditarEmail")]
        [Authorize(Roles = "Administrador,0,6")]
        public async Task<IActionResult> MIG_Usuario_EditarEmail([FromBody] MIG_UsuariosDTO item)
        {
            return await HandleAsync(async () => await _usuarioService.MIG_Usuario_EditarEmail(item), "Usuario/MIG_Usuario_EditarEmail Exitoso");
        }

        [HttpPost]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] MIG_UsuariosDTO item)
        {
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var rolClaim = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
            bool esAdmin = User.IsInRole("Administrador") || rolClaim == "0" || rolClaim == "6";
            if (!esAdmin && (currentUserId == null || currentUserId != item.iCveUsuario.ToString()))
            {
                return Forbid();
            }
            return await HandleAsync(async () => await _usuarioService.EditarUsuario(item), "Usuario/Editar Exitoso");
        }

        [HttpPost]
        [Route("REDABI_RestaurarPassword")]
        [Authorize(Roles = "Administrador,0,6")]
        public async Task<IActionResult> REDABI_RestaurarPassword([FromBody] REDABI_LeerListaUsuariosDTO item)
        {
            return await HandleAsync(async () => await _usuarioService.REDABI_RestaurarPassword(item), "Usuario/REDABI_RestaurarPassword Exitoso");
        }

        [HttpPost]
        [Route("REDABI_RestaurarUsuarioEstatus")]
        [Authorize(Roles = "Administrador,0,6")]
        public async Task<IActionResult> REDABI_RestaurarUsuarioEstatus([FromBody] REDABI_LeerListaUsuariosDTO item)
        {
            return await HandleAsync(async () => await _usuarioService.REDABI_RestaurarUsuarioEstatus(item), "Usuario/REDABI_RestaurarUsuarioEstatus Exitoso");
        }



        [HttpGet]
        [Route("REDABI_LeerListaUsuarios/{iCveEntidadFederativa:int}")]
        public async Task<IActionResult> REDABI_LeerListaUsuarios(int? iCveEntidadFederativa)
        {
            return await HandleAsync(async () => await _usuarioService.REDABI_LeerListaUsuarios(iCveEntidadFederativa), "Usuario/REDABI_LeerListaUsuarios Exitoso");
        }


        [AllowAnonymous]
        [HttpGet]
        [Route("ValidarBloqueo/{cUsuario}")]
        public async Task<IActionResult> ValidarBloqueo(string cUsuario)
        {
            return await HandleAsync(async () => await _usuarioService.ValidarBloqueo(cUsuario), "ValidarBloqueo Exitoso");
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("RegistrarIntentoFallido")]
        public async Task<IActionResult> RegistrarIntentoFallido([FromBody] MIG_UsuariosLoginDTO req)
        {
            return await HandleAsync(async () => await _usuarioService.RegistrarIntentoFallido(req.cUsuario ?? "", req.cIP ?? ""), "RegistrarIntentoFallido Exitoso");
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("RegistrarLoginExitoso")]
        public async Task<IActionResult> RegistrarLoginExitoso([FromBody] MIG_UsuariosLoginDTO req)
        {
            return await HandleAsync(async () => await _usuarioService.RegistrarLoginExitoso(req.cUsuario ?? "", req.cIP ?? "", req.iCveUsuario ?? 0), "RegistrarLoginExitoso Exitoso");
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("Verificar2FAHabilitado/{iCveUsuario:int}")]
        public async Task<IActionResult> Verificar2FAHabilitado(int iCveUsuario)
        {
            return await HandleAsync(async () => await _usuarioService.Verificar2FAHabilitado(iCveUsuario), "Verificar2FAHabilitado Exitoso");
        }

        [HttpPost]
        [Route("Configurar2FA")]
        public async Task<IActionResult> Configurar2FA([FromBody] REDABI_Config2FADTO config)
        {
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var rolClaim = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
            bool esAdmin = User.IsInRole("Administrador") || rolClaim == "0" || rolClaim == "6";
            if (!esAdmin && (currentUserId == null || currentUserId != config.iCveUsuario.ToString()))
            {
                return Forbid();
            }
            return await HandleAsync(async () => await _usuarioService.Configurar2FA(config.iCveUsuario, config.bHabilitado ?? false, config.cSecretKey ?? ""), "Configurar2FA Exitoso");
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("GenerarTokenVerificacion")]
        public async Task<IActionResult> GenerarTokenVerificacion([FromBody] REDABI_TokensVerificacionDTO req)
        {
            return await HandleAsync(async () =>
            {
                await _usuarioService.GenerarTokenVerificacion(req.iCveUsuario, req.iTipoToken ?? 1, req.cIP ?? "");
                return (object)new { enviado = true, mensaje = "Código de verificación generado y enviado al correo registrado" };
            }, "GenerarTokenVerificacion Exitoso");
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("ValidarTokenVerificacion")]
        public async Task<IActionResult> ValidarTokenVerificacion([FromBody] REDABI_TokensVerificacionDTO req)
        {
            return await HandleAsync(async () => await _usuarioService.ValidarTokenVerificacion(req.iCveUsuario, req.cToken ?? "", req.iTipoToken ?? 1), "ValidarTokenVerificacion Exitoso");
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("IntentoVerificacionFallido/{iCveUsuario:int}")]
        public async Task<IActionResult> IntentoVerificacionFallido(int iCveUsuario)
        {
            return await HandleAsync(async () => await _usuarioService.IntentoVerificacionFallido(iCveUsuario), "IntentoVerificacionFallido Exitoso");
        }

    }
}
   