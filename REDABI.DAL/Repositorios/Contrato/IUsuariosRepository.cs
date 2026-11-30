using REDABI.DTO;
using REDABI.Model;

namespace REDABI.DAL.Repositorios.Contrato
{
    public interface IUsuariosRepository : IGenericRepository<MIG_Usuarios>
    {
        Task<List<REDABI_LeerListaUsuariosDTO>?> REDABI_LeerListaUsuarios(int? iCveEntidadFederativa);
        Task<bool> REDABI_RestaurarPassword(REDABI_LeerListaUsuariosDTO item);
        Task<DateTime> LeerFechaLimiteDRAKKAR();
        Task<bool> REDABI_RestaurarUsuarioEstatus(int? iCveUsuario);
        Task<bool> ValidarBloqueo(string cUsuario);
        Task<dynamic> RegistrarIntentoFallido(string cUsuario, string cIP);
        Task<bool> RegistrarLoginExitoso(string cUsuario, string cIP, int iCveUsuario);
        Task<REDABI_Config2FADTO> Verificar2FAHabilitado(int iCveUsuario);
        Task<bool> Configurar2FA(int iCveUsuario, bool bHabilitado, string cSecretKey);
        Task<string> GenerarTokenVerificacion(int iCveUsuario, int iTipoToken, string cIP);
        Task<bool> ValidarTokenVerificacion(int iCveUsuario, string cToken, int iTipoToken);
        Task<dynamic> IntentoVerificacionFallido(int iCveUsuario);
        Task<List<MIG_UsuariosListaDTO>> ListaUsuarios(MIG_UsuariosListaDTO filtro);
        Task<bool> _Acceso_Registro(int iCveUsuario);
        Task<bool> DesbloquearUsuario(int iCveUsuario, int iCveUsuarioAdmin);
        Task<bool> EditarUsuarioSP(MIG_UsuariosDTO usuario);
        Task<int> CrearUsuarioSP(MIG_UsuariosDTO usuario);
        Task<MIG_UsuariosListaDTO?> ObtenerUsuarioDetalladoSP(int iCveUsuario);
        Task<bool> CambiarPasswordSP(int iCveUsuario, string cPassword);
        Task<V_UsuarioRolDetalle?> LoginSP(string cUsuario, string cPassword);
        Task<List<V_MIG_RolPaginaPermisos>> LeerPermisosSP(int iCveRol);
        Task<List<MIG_UsuariosListaDTO>> ReporteUsuariosSP(AdminFiltrosReporteDTO filtros);
        Task<V_DatosTecnicoDTO?> BuscarTecnicoPorCURP(string cCURP);
        Task<int> CrearRolSP(string cDescRol, int iCveEstatus);
        Task<bool> EditarRolSP(int iCveRol, string cDescRol, int iCveEstatus);
        Task<List<MIG_CatRolDTO>> ObtenerRolesSP();
    }
}


