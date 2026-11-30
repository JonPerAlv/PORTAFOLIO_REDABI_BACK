using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Model;
using REDABI.Utility;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using REDABI.Model;
using AutoMapper;

namespace REDABI.BLL.Servicios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IGenericRepository<MIG_Usuarios> _iMIG_Usuarios;
        private readonly IGenericRepository<V_MIG_RolPaginaPermisos> _iV_MIG_RolPaginaPermisos;
        private readonly IMapper _mapper;
        private readonly IGenericRepository<MIG_UsuariosAcceso> _mIG_UsuariosAccesoRepositorio;
        private readonly IUsuariosRepository _mIG_UsuariosRepositorio;
        private readonly IGenericRepository<V_UsuarioRolDetalle> _v_UsuarioRolDetalleRepositorio;
        private readonly IEmailService _emailService;

        public UsuarioService(
            IUsuariosRepository iUsuariosRepository,
            IGenericRepository<V_UsuarioRolDetalle> v_UsuarioRolDetalleRepositorio,
            IGenericRepository<MIG_UsuariosAcceso> mIG_UsuariosAccesoRepositorio,
            IGenericRepository<MIG_Usuarios> iMIG_Usuarios,
            IGenericRepository<V_MIG_RolPaginaPermisos> iV_MIG_RolPaginaPermisos,
            IMapper mapper,
            IEmailService emailService)
        {
            _mIG_UsuariosRepositorio = iUsuariosRepository;
            _mIG_UsuariosAccesoRepositorio = mIG_UsuariosAccesoRepositorio;
            _v_UsuarioRolDetalleRepositorio = v_UsuarioRolDetalleRepositorio;
            _iV_MIG_RolPaginaPermisos = iV_MIG_RolPaginaPermisos;
            _iMIG_Usuarios = iMIG_Usuarios;
            _mapper = mapper;
            _emailService = emailService;
        }

        public async Task<MIG_UsuariosAccesoDTO> _IniciarSesion(MIG_UsuariosLoginDTO modelo, IConfiguration _config)
        {
            if (await this.ValidarBloqueo(modelo.cUsuario))
            {
                throw new TaskCanceledException("Usuario bloqueado temporalmente por demasiados intentos fallidos. Intente de nuevo en 5 minutos.");
            }

            DateTime fechaActual = DateTime.Now;
            DateTime fechaLimite = fechaActual; //await this._mIG_UsuariosRepositorio.LeerFechaLimiteDRAKKAR();
            if (fechaActual <= fechaLimite)
            {
                string sPass = Encrypt.GetSHA256(modelo.cPassword);
                var User = await _mIG_UsuariosRepositorio.LoginSP(modelo.cUsuario, sPass);
                
                if (User == null)
                {
                    throw new TaskCanceledException("Usuario o contraseña incorrecto, revisar que esté en mayúsculas o minúsculas según corresponda.");
                }

                if (User.iCveEstatus == 2)
                {
                    throw new TaskCanceledException("Usuario Inactivo por no utilizarse en más de 1 mes, solicitar reactivación a Soporte Técnico");
                }

                if (User.iCveEstatus == 3 || User.iCveEstatus == 0)
                {
                    throw new TaskCanceledException("Usuario deshabilitado, solicitar reactivación a Soporte Técnico");
                }

                // Registro de acceso (ya usa SP)
                await _mIG_UsuariosRepositorio._Acceso_Registro(User.iCveUsuario);

                var resultado = _mapper.Map<MIG_UsuariosAccesoDTO>(User);
                resultado.cNombrePersona = User.cNombrePersona;
                resultado.Token = GenerarToken(User, _config);
                resultado.dFechaUltimoAcceso = DateTime.Now;
                return resultado;
            }
            else
            {
                throw new TaskCanceledException("Error C8$");
            }
        }

        public async Task<MIG_UsuariosAccesoDTO> _RenewToken(MIG_UsuariosAccesoDTO modelo, IConfiguration _config)
        {
            if (!modelo.iCveUsuario.HasValue)
                throw new TaskCanceledException("ID de usuario no proporcionado");

            var User = await _mIG_UsuariosRepositorio.ObtenerUsuarioDetalladoSP(modelo.iCveUsuario.Value);
            if (User == null)
            {
                throw new TaskCanceledException("Usuario no encontrado");
            }

            if (User.iCveEstatus != 1)
            {
                throw new TaskCanceledException("Usuario inactivo o suspendido. La sesión no puede ser renovada.");
            }

            // Registro de renovación de sesión en BD para auditoría y trazabilidad
            await _mIG_UsuariosRepositorio._Acceso_Registro(User.iCveUsuario ?? modelo.iCveUsuario.Value);

            var resultado = _mapper.Map<MIG_UsuariosAccesoDTO>(User);
            resultado.Token = GenerarToken(_mapper.Map<V_UsuarioRolDetalle>(User), _config);
            resultado.dFechaUltimoAcceso = DateTime.Now;
            return resultado;
        }

        public async Task<V_UsuarioRolDetalleDTO> Detalle(int iCveUsuario)
        {
            var user = await _mIG_UsuariosRepositorio.ObtenerUsuarioDetalladoSP(iCveUsuario);
            return _mapper.Map<V_UsuarioRolDetalleDTO>(user);
        }

        public string GenerarToken(V_UsuarioRolDetalle user, IConfiguration _config)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));
            if (_config == null)
                throw new ArgumentNullException(nameof(_config));
            
            var jwtKey = _config["Jwt:Key"];
            var jwtIssuer = _config["Jwt:Issuer"];
            var jwtAudience = _config["Jwt:Audience"];
            var jwtExpireMinutes = _config["Jwt:ExpireMinutes"];
            
            if (string.IsNullOrEmpty(jwtKey) || string.IsNullOrEmpty(jwtIssuer) || string.IsNullOrEmpty(jwtAudience) || string.IsNullOrEmpty(jwtExpireMinutes))
            {
                throw new ApplicationException("Configuración JWT incompleta en appsettings.json");
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.cUsuario ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.iCveUsuario.ToString()), 
                new Claim("cDescEntidadFederativa", user.cDescEntidadFederativa?.Trim() ?? "N/A"),
                new Claim(ClaimTypes.Role, user.cDescRol ?? ""),
                new Claim(ClaimTypes.Role, user.iCveRol.ToString()),
                new Claim("iCveRol", user.iCveRol.ToString()),
                new Claim("iCveEntidadFederativa", user.iCveEntidadFederativa?.ToString() ?? ""),
                new Claim("iCveEstatus", user.iCveEstatus.ToString()),
                // JCF resuelve la identidad del técnico desde aquí, no desde la query.
                new Claim("iCveTecnico", user.iCveTecnico?.ToString() ?? "")
            };

            // Asegurar compatibilidad canónica para roles administrativos
            if (user.iCveRol == 0 || (user.cDescRol != null && user.cDescRol.Contains("Admin", StringComparison.OrdinalIgnoreCase)))
            {
                if (!claims.Any(c => c.Type == ClaimTypes.Role && c.Value == "Administrador"))
                {
                    claims.Add(new Claim(ClaimTypes.Role, "Administrador"));
                }
            }
            
            var token = new JwtSecurityToken(issuer: jwtIssuer, audience: jwtAudience, claims: claims, expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtExpireMinutes)), signingCredentials: credentials);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<List<V_MIG_RolPaginaPermisosDTO>> LeerRolPermisos(int iCveRol)
        {
            var res = await _mIG_UsuariosRepositorio.LeerPermisosSP(iCveRol);
            return _mapper.Map<List<V_MIG_RolPaginaPermisosDTO>>(res);
        }

        public async Task<bool> RestartUsuariosPass()
        {
            // Este método es de mantenimiento, se podría dejar o migrar si es frecuente
            return true; 
        }

        public async Task<bool> ValidarToken(string token, IConfiguration config)
        {
            try
            {
                return JWT.validarToken(token, config);
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> cambiarPassword(CambioPasswordDTO modelo)
        {
            if (!modelo.iCveUsuario.HasValue)
                throw new TaskCanceledException("ID de usuario no proporcionado");

            // Obtener el nombre de usuario actual para el LoginSP
            var userDetail = await _mIG_UsuariosRepositorio.ObtenerUsuarioDetalladoSP(modelo.iCveUsuario.Value);
            if (userDetail == null || string.IsNullOrEmpty(userDetail.cUsuario))
                throw new TaskCanceledException("Usuario no encontrado");

            string sPassActual = Encrypt.GetSHA256(modelo.cPasswordActual);
            var usuarioEncontrado = await _mIG_UsuariosRepositorio.LoginSP(userDetail.cUsuario, sPassActual);
            
            if (usuarioEncontrado == null)
                throw new TaskCanceledException("La contraseña actual es incorrecta");

            string sPassNuevo = Encrypt.GetSHA256(modelo.cPasswordNuevo);
            return await _mIG_UsuariosRepositorio.CambiarPasswordSP(usuarioEncontrado.iCveUsuario, sPassNuevo);
        }

        public async Task<bool> MIG_Usuario_EditarEmail(MIG_UsuariosDTO item)
        {
            try
            {
                // El SP MIG_Usuarios_Editar ya maneja la sincronización bidireccional y la unicidad
                return await _mIG_UsuariosRepositorio.EditarUsuarioSP(item);
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> EditarUsuario(MIG_UsuariosDTO item)
        {
            try
            {
                if (item.bHabilitado2FA.HasValue && item.iCveUsuario.HasValue)
                {
                    await _mIG_UsuariosRepositorio.Configurar2FA(item.iCveUsuario.Value, item.bHabilitado2FA.Value, item.bHabilitado2FA.Value ? "EMAIL_2FA" : "");
                }
                return await _mIG_UsuariosRepositorio.EditarUsuarioSP(item);
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<REDABI_LeerListaUsuariosDTO>?> REDABI_LeerListaUsuarios(int? iCveEntidadFederativa)
        {
            var respuesta = await _mIG_UsuariosRepositorio.REDABI_LeerListaUsuarios(iCveEntidadFederativa);
            return _mapper.Map<List<REDABI_LeerListaUsuariosDTO>>(respuesta);
        }

        public async Task<bool> REDABI_RestaurarPassword(REDABI_LeerListaUsuariosDTO item)
        {
            try
            {
                var usuario = await _iMIG_Usuarios.Obtener(f => f.iCveUsuario == item.iCveUsuario);
                if (usuario != null)
                {
                    string passToHash = !string.IsNullOrEmpty(item.cCURP) ? item.cCURP : item.cUsuario;
                    
                    var userDTO = new MIG_UsuariosDTO
                    {
                        iCveUsuario = usuario.iCveUsuario,
                        cPassword = Encrypt.GetSHA256(passToHash),
                        iCveUsuarioModifica = 1 // Admin
                    };

                    return await _mIG_UsuariosRepositorio.EditarUsuarioSP(userDTO);
                }
                return false;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> REDABI_RestaurarUsuarioEstatus(REDABI_LeerListaUsuariosDTO item)
        {
            return await _mIG_UsuariosRepositorio.REDABI_RestaurarUsuarioEstatus(item.iCveUsuario);
        }

        public async Task<bool> ValidarBloqueo(string cUsuario)
        {
            return await _mIG_UsuariosRepositorio.ValidarBloqueo(cUsuario);
        }

        public async Task<dynamic> RegistrarIntentoFallido(string cUsuario, string cIP)
        {
            return await _mIG_UsuariosRepositorio.RegistrarIntentoFallido(cUsuario, cIP);
        }

        public async Task<bool> RegistrarLoginExitoso(string cUsuario, string cIP, int iCveUsuario)
        {
            return await _mIG_UsuariosRepositorio.RegistrarLoginExitoso(cUsuario, cIP, iCveUsuario);
        }

        public async Task<REDABI_Config2FADTO> Verificar2FAHabilitado(int iCveUsuario)
        {
            return await _mIG_UsuariosRepositorio.Verificar2FAHabilitado(iCveUsuario);
        }

        public async Task<bool> Configurar2FA(int iCveUsuario, bool bHabilitado, string cSecretKey)
        {
            return await _mIG_UsuariosRepositorio.Configurar2FA(iCveUsuario, bHabilitado, cSecretKey);
        }

        public async Task<string> GenerarTokenVerificacion(int iCveUsuario, int iTipoToken, string cIP)
        {
            var token = await _mIG_UsuariosRepositorio.GenerarTokenVerificacion(iCveUsuario, iTipoToken, cIP);
            var usuario = await _v_UsuarioRolDetalleRepositorio.Obtener(u => u.iCveUsuario == iCveUsuario);

            if (usuario != null && !string.IsNullOrEmpty(usuario.cEmail) && !string.IsNullOrEmpty(token))
            {
                string emailCapture = usuario.cEmail;
                string usuarioCapture = usuario.cUsuario ?? "";
                string tokenCapture = token;
                string body = $@"
                    <h2>REDABI: Registro Digital para la Alimentaci&oacute;n para el Bienestar</h2>
                    <p>Hola <b>{usuarioCapture}</b>,</p>
                    <p>Su c&oacute;digo de verificaci&oacute;n 2FA es: <b>{tokenCapture}</b></p>
                    <p>Este c&oacute;digo expira en 15 minutos.</p>";

                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailService.EnviarCorreo(emailCapture, "Código de Verificación 2FA - REDABI", body);
                        Console.WriteLine($"[2FA] Correo enviado exitosamente a {emailCapture}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[2FA] FALLO al enviar correo a {emailCapture}: {ex.Message}");
                    }
                });
            }

            // SEGURIDAD: Nunca retornar el código de verificación al cliente HTTP (Oficio ALIMENTACIÓN/UAF/GS/569/2026, punto 12)
            return "";
        }

        public async Task<bool> ValidarTokenVerificacion(int iCveUsuario, string cToken, int iTipoToken)
        {
            var esValido = await _mIG_UsuariosRepositorio.ValidarTokenVerificacion(iCveUsuario, cToken, iTipoToken);
            if (!esValido)
            {
                // Control autónomo de intentos fallidos desde el servidor
                try
                {
                    await _mIG_UsuariosRepositorio.IntentoVerificacionFallido(iCveUsuario);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[2FA] Error al registrar intento fallido en servidor: {ex.Message}");
                }
            }
            return esValido;
        }

        public async Task<dynamic> IntentoVerificacionFallido(int iCveUsuario)
        {
            return await _mIG_UsuariosRepositorio.IntentoVerificacionFallido(iCveUsuario);
        }
    }
}



