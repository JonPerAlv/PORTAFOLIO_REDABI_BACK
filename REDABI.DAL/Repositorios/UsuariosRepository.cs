using AutoMapper;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using REDABI.DAL.DBContext;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Model;
using REDABI.Utility;
using System.Data;

namespace REDABI.DAL.Repositorios
{
    public class UsuariosRepository : GenericRepository<MIG_Usuarios>, IUsuariosRepository
    {
        private readonly IMapper _mapper;
        public UsuariosRepository(admin_REDABIContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<List<REDABI_LeerListaUsuariosDTO>?> REDABI_LeerListaUsuarios(int? iCveEntidadFederativa)
        {
            try
            {
                var parameters = new DynamicParameters();
                using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
                if (iCveEntidadFederativa.HasValue)
                    parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa);
                var respuesta = await _connection.QueryAsync("dbo.REDABI_LeerListaUsuarios", parameters, commandType: CommandType.StoredProcedure);
                return _mapper.Map<List<REDABI_LeerListaUsuariosDTO>>(respuesta);
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> REDABI_RestaurarPassword(REDABI_LeerListaUsuariosDTO item)
        {
            bool resultado = false;
            try
            {
                var parameters = new DynamicParameters();
                using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
                parameters.Add("@iCveUsuario", item.iCveUsuario);
                await _connection.ExecuteAsync("dbo.REDABI_RestaurarPassword", parameters, commandType: CommandType.StoredProcedure);
                resultado = true;
            }
            catch
            {
                throw;
            }

            return resultado;
        }

        public async Task<DateTime> LeerFechaLimiteDRAKKAR()
        {
            var fecha = new DateTime(2026, 03, 15); // Año, mes, día
            return await Task.FromResult(fecha);
        }

        public async Task<bool> REDABI_RestaurarUsuarioEstatus(int? iCveUsuario)
        {
            bool resultado = false;
            try
            {
                var parameters = new DynamicParameters();
                using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
                parameters.Add("@iCveUsuario", iCveUsuario);
                await _connection.ExecuteAsync("dbo.REDABI_RestaurarUsuarioEstatus", parameters, commandType: CommandType.StoredProcedure);
                resultado = true;
            }
            catch
            {
                throw;
            }

            return resultado;
        }

        public async Task<bool> ValidarBloqueo(string cUsuario)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@cUsuario", cUsuario);
            var result = await _connection.QueryFirstOrDefaultAsync<dynamic>("dbo.REDABI_SP_ValidarBloqueo", parameters, commandType: CommandType.StoredProcedure);
            return result != null && Convert.ToBoolean(result.bBloqueado);
        }

        public async Task<dynamic> RegistrarIntentoFallido(string cUsuario, string cIP)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@cUsuario", cUsuario);
            parameters.Add("@cIP", cIP);
            return await _connection.QueryFirstOrDefaultAsync<dynamic>("dbo.REDABI_SP_RegistrarIntentoFallido", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> RegistrarLoginExitoso(string cUsuario, string cIP, int iCveUsuario)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@cUsuario", cUsuario);
            parameters.Add("@cIP", cIP);
            parameters.Add("@iCveUsuario", iCveUsuario);
            await _connection.ExecuteAsync("dbo.REDABI_SP_LoginExitoso", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<REDABI_Config2FADTO> Verificar2FAHabilitado(int iCveUsuario)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@iCveUsuario", iCveUsuario);
            return await _connection.QueryFirstOrDefaultAsync<REDABI_Config2FADTO>("dbo.REDABI_SP_Verificar2FAHabilitado", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> Configurar2FA(int iCveUsuario, bool bHabilitado, string cSecretKey)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@iCveUsuario", iCveUsuario);
            parameters.Add("@bHabilitado", bHabilitado);
            parameters.Add("@cSecretKey", cSecretKey);
            var result = await _connection.QueryFirstOrDefaultAsync<dynamic>("dbo.REDABI_SP_Configurar2FA", parameters, commandType: CommandType.StoredProcedure);
            return result != null && result.Resultado == 1;
        }

        public async Task<string> GenerarTokenVerificacion(int iCveUsuario, int iTipoToken, string cIP)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@iCveUsuario", iCveUsuario);
            parameters.Add("@iTipoToken", iTipoToken);
            parameters.Add("@cIP", cIP);
            var result = await _connection.QueryFirstOrDefaultAsync<dynamic>("dbo.REDABI_SP_GenerarTokenVerificacion", parameters, commandType: CommandType.StoredProcedure);
            return result != null ? (string)result.Token : null;
        }

        public async Task<bool> ValidarTokenVerificacion(int iCveUsuario, string cToken, int iTipoToken)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@iCveUsuario", iCveUsuario);
            parameters.Add("@cToken", cToken);
            parameters.Add("@iTipoToken", iTipoToken);
            var result = await _connection.QueryFirstOrDefaultAsync<dynamic>("dbo.REDABI_SP_ValidarTokenVerificacion", parameters, commandType: CommandType.StoredProcedure);
            return result != null && Convert.ToBoolean(result.Valido);
        }

        public async Task<dynamic> IntentoVerificacionFallido(int iCveUsuario)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@iCveUsuario", iCveUsuario);
            return await _connection.QueryFirstOrDefaultAsync<dynamic>("dbo.REDABI_SP_IntentoVerificacionFallido", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<List<MIG_UsuariosListaDTO>> ListaUsuarios(MIG_UsuariosListaDTO filtro)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@iCveUsuario", filtro.iCveUsuario);
            parameters.Add("@cUsuario", filtro.cUsuario);
            var respuesta = await _connection.QueryAsync("dbo.MIG_Usuarios_Read", parameters, commandType: CommandType.StoredProcedure);
            return _mapper.Map<List<MIG_UsuariosListaDTO>>(respuesta);
        }

        public async Task<bool> _Acceso_Registro(int iCveUsuario)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@iCveUsuario", iCveUsuario);
            await _connection.ExecuteAsync("dbo.MIG_UsuariosAcceso_Registro", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }
        
        public async Task<bool> DesbloquearUsuario(int iCveUsuario, int iCveUsuarioAdmin)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@iCveUsuario", iCveUsuario);
            parameters.Add("@iCveUsuarioAdmin", iCveUsuarioAdmin);
            await _connection.ExecuteAsync("dbo.REDABI_SP_DesbloquearUsuario", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> EditarUsuarioSP(MIG_UsuariosDTO usuario)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@iCveUsuario", usuario.iCveUsuario);
            parameters.Add("@cUsuario", usuario.cUsuario);
            parameters.Add("@cNombrePersona", usuario.cNombrePersona);
            parameters.Add("@cEmail", usuario.cEmail);
            parameters.Add("@cPassword", usuario.cPassword);
            parameters.Add("@iCveRol", usuario.iCveRol);
            parameters.Add("@iCveEstatus", usuario.iCveEstatus);
            parameters.Add("@iCveUsuarioModifica", usuario.iCveUsuarioModifica);
            // Entidad federativa (opcional) - enviar al SP si viene en el DTO
            parameters.Add("@iCveEntidadFederativa", usuario.iCveEntidadFederativa);

            await _connection.ExecuteAsync("dbo.MIG_Usuarios_Editar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<int> CrearUsuarioSP(MIG_UsuariosDTO usuario)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@cUsuario", usuario.cUsuario);
            parameters.Add("@cNombrePersona", usuario.cNombrePersona);
            parameters.Add("@cEmail", usuario.cEmail);
            parameters.Add("@cPassword", usuario.cPassword);
            parameters.Add("@iCveRol", usuario.iCveRol);
            parameters.Add("@iCveEntidadFederativa", usuario.iCveEntidadFederativa);
            // Opcionales para creación desde técnico (CURP / iCveTecnico)
            parameters.Add("@iCveTecnico", usuario.iCveTecnico);
            parameters.Add("@cCURP", usuario.cCURP);
            parameters.Add("@iCveEstatus", usuario.iCveEstatus ?? 1);

            return await _connection.QuerySingleAsync<int>("dbo.MIG_Usuarios_Create", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<MIG_UsuariosListaDTO?> ObtenerUsuarioDetalladoSP(int iCveUsuario)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@iCveUsuario", iCveUsuario);

            return await _connection.QueryFirstOrDefaultAsync<MIG_UsuariosListaDTO>("dbo.MIG_Usuarios_GetDetail", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> CambiarPasswordSP(int iCveUsuario, string cPassword)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@iCveUsuario", iCveUsuario);
            parameters.Add("@cPassword", cPassword);

            await _connection.ExecuteAsync("dbo.MIG_Usuarios_CambiarPassword", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<V_UsuarioRolDetalle?> LoginSP(string cUsuario, string cPassword)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@cUsuario", cUsuario);
            parameters.Add("@cPassword", cPassword);

            return await _connection.QueryFirstOrDefaultAsync<V_UsuarioRolDetalle>("dbo.MIG_Usuarios_Login", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<List<V_MIG_RolPaginaPermisos>> LeerPermisosSP(int iCveRol)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@iCveRol", iCveRol);

            var result = await _connection.QueryAsync<V_MIG_RolPaginaPermisos>("dbo.MIG_Permisos_LeerPorRol", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<MIG_UsuariosListaDTO>> ReporteUsuariosSP(AdminFiltrosReporteDTO filtros)
        {
            var parameters = new DynamicParameters();
            using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@iCveRol", filtros.iCveRol);
            parameters.Add("@iCveEntidadFederativa", filtros.iCveEntidadFederativa);
            parameters.Add("@iCveEstatus", filtros.iCveEstatus);
            parameters.Add("@dFechaInicio", filtros.dFechaInicio);
            parameters.Add("@dFechaFin", filtros.dFechaFin);

            var result = await _connection.QueryAsync<MIG_UsuariosListaDTO>("dbo.MIG_Usuarios_Reporte", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<V_DatosTecnicoDTO?> BuscarTecnicoPorCURP(string cCURP)
        {
            try
            {
                using var _connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await _connection.OpenAsync();
                
                var parameters = new DynamicParameters();
                parameters.Add("@cCURP", cCURP);
                return await _connection.QueryFirstOrDefaultAsync<V_DatosTecnicoDTO>(
                    "dbo.REDABI_BuscarTecnicoPorCURP",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar técnico por CURP: {ex.Message}", ex);
            }
        }

        public async Task<int> CrearRolSP(string cDescRol, int iCveEstatus)
        {
            var parameters = new DynamicParameters();
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@cDescRol", cDescRol);
            parameters.Add("@iCveEstatus", iCveEstatus);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.MIG_CatRol_Agregar", 
                parameters, 
                commandType: CommandType.StoredProcedure
            );
            if (result != null && result.iCveRol != null)
            {
                return (int)result.iCveRol;
            }
            return 1;
        }

        public async Task<bool> EditarRolSP(int iCveRol, string cDescRol, int iCveEstatus)
        {
            var parameters = new DynamicParameters();
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            parameters.Add("@iCveRol", iCveRol);
            parameters.Add("@cDescRol", cDescRol);
            parameters.Add("@iCveEstatus", iCveEstatus);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.MIG_CatRol_Editar", 
                parameters, 
                commandType: CommandType.StoredProcedure
            );
            return result != null;
        }

        public async Task<List<MIG_CatRolDTO>> ObtenerRolesSP()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            var result = await connection.QueryAsync<MIG_CatRolDTO>(
                "dbo.MIG_CatRol_Lista", 
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
    }
}

