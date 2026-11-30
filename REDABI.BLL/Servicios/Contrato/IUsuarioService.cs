using Microsoft.Extensions.Configuration;
using REDABI.DTO;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface IUsuarioService
    {
        Task<V_UsuarioRolDetalleDTO> Detalle(int iCveUsuario);
        Task<MIG_UsuariosAccesoDTO> _IniciarSesion(MIG_UsuariosLoginDTO modelo, IConfiguration _config);
        Task<MIG_UsuariosAccesoDTO> _RenewToken(MIG_UsuariosAccesoDTO sesion, IConfiguration _config);
        Task<List<V_MIG_RolPaginaPermisosDTO>> LeerRolPermisos(int iCveRol);
        Task<bool> RestartUsuariosPass();
        Task<bool> ValidarToken(string token, IConfiguration config);
        Task<bool> cambiarPassword(CambioPasswordDTO usuario);
        Task<bool> MIG_Usuario_EditarEmail(MIG_UsuariosDTO item);
        Task<bool> EditarUsuario(MIG_UsuariosDTO item);
        Task<List<REDABI_LeerListaUsuariosDTO>?> REDABI_LeerListaUsuarios(int? iCveEntidadFederativa);
        Task<bool> REDABI_RestaurarPassword(REDABI_LeerListaUsuariosDTO item);
        Task<bool> REDABI_RestaurarUsuarioEstatus(REDABI_LeerListaUsuariosDTO item);
        Task<bool> ValidarBloqueo(string cUsuario);
        Task<dynamic> RegistrarIntentoFallido(string cUsuario, string cIP);
        Task<bool> RegistrarLoginExitoso(string cUsuario, string cIP, int iCveUsuario);
        Task<REDABI_Config2FADTO> Verificar2FAHabilitado(int iCveUsuario);
        Task<bool> Configurar2FA(int iCveUsuario, bool bHabilitado, string cSecretKey);
        Task<string> GenerarTokenVerificacion(int iCveUsuario, int iTipoToken, string cIP);
        Task<bool> ValidarTokenVerificacion(int iCveUsuario, string cToken, int iTipoToken);
        Task<dynamic> IntentoVerificacionFallido(int iCveUsuario);
    }
}


