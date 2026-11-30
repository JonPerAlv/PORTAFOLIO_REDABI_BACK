using Dapper;
using Microsoft.Data.SqlClient;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using System.Data;

namespace REDABI.DAL.Repositorios
{
    public class CargaMasivaRepository : ICargaMasivaRepository
    {
        public async Task<bool> ExisteTecnicoPorCURP(string curp)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    var count = await connection.ExecuteScalarAsync<int>(
                        "dbo.SP_REDABI_CargaMasiva_ExisteTecnico",
                        new { cCURP = curp },
                        commandType: CommandType.StoredProcedure);
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al verificar existencia de técnico por CURP: {ex.Message}", ex);
            }
        }

        public async Task<bool> ExisteUsuarioPorEmail(string email)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    var count = await connection.ExecuteScalarAsync<int>(
                        "dbo.SP_REDABI_CargaMasiva_ExisteUsuario",
                        new { cEmail = email },
                        commandType: CommandType.StoredProcedure);
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al verificar existencia de usuario por email: {ex.Message}", ex);
            }
        }

        public async Task<CatEntidadFederativaDTO?> BuscarEntidadPorNombre(string nombre)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    var entidad = await connection.QueryFirstOrDefaultAsync<CatEntidadFederativaDTO>(
                        "dbo.SP_REDABI_CargaMasiva_BuscarEntidad",
                        new { Nombre = nombre.Trim() },
                        commandType: CommandType.StoredProcedure
                    );
                    return entidad;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar entidad federativa: {ex.Message}", ex);
            }
        }

        public async Task<CatMunicipioDTO?> BuscarMunicipioPorNombre(int iCveEntidadFederativa, string nombre)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    var municipio = await connection.QueryFirstOrDefaultAsync<CatMunicipioDTO>(
                        "dbo.SP_REDABI_CargaMasiva_BuscarMunicipio",
                        new { iCveEntidadFederativa, Nombre = nombre.Trim() },
                        commandType: CommandType.StoredProcedure
                    );
                    return municipio;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar municipio: {ex.Message}", ex);
            }
        }

        public async Task<int> CrearTecnico(V_DatosTecnicoDTO tecnico)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    
                    // Generar hash de la contraseña (CURP por defecto)
                    string sPassHashed = Encrypt.GetSHA256(tecnico.cCURP);

                    var parameters = new DynamicParameters();
                    
                    // PARÁMETROS EN EL ORDEN EXACTO DEL SP REAL EN LA BASE DE DATOS
                    // (verificado con INFORMATION_SCHEMA.PARAMETERS)
                    parameters.Add("@cCURP", tecnico.cCURP);
                    parameters.Add("@cNombre", tecnico.cNombre);
                    parameters.Add("@cPrimerApellido", tecnico.cPrimerApellido);
                    parameters.Add("@cSegundoApellido", tecnico.cSegundoApellido);
                    parameters.Add("@iCveTecnicoCargo", tecnico.iCveTecnicoCargo ?? 1);
                    parameters.Add("@iCveEntidadFederativa", tecnico.iCveEntidadFederativa);
                    parameters.Add("@iCveMunicipio", tecnico.iCveMunicipio);
                    parameters.Add("@cLocalidad", tecnico.cLocalidad);
                    parameters.Add("@iCvePerfilAcademico", tecnico.iCvePerfilAcademico ?? 1);
                    parameters.Add("@iCveLenguaIndigena", tecnico.iCveLenguaIndigena);
                    parameters.Add("@iCveGrupoIndigena", tecnico.iCveGrupoIndigena);
                    parameters.Add("@cTelefono", tecnico.cTelefono);
                    parameters.Add("@cEmail", tecnico.cEmail);
                    parameters.Add("@dFechaIngreso", tecnico.dFechaIngreso ?? DateTime.Now);
                    parameters.Add("@iCveEntidadFederativa_Nacimiento", tecnico.iCveEntidadFederativa_Nacimiento);
                    parameters.Add("@iCveGradoAcademico", tecnico.iCveGradoAcademico);
                    parameters.Add("@iCveEstatusAcademico", tecnico.iCveEstatusAcademico);
                    parameters.Add("@cSedeLaboral", tecnico.cSedeLaboral);
                    parameters.Add("@bHablaLenguaIndigena", tecnico.bHablaLenguaIndigena);
                    parameters.Add("@iCveUsuarioRegistro", tecnico.iCveUsuarioRegistro);
                    parameters.Add("@iCvePuesto", tecnico.iCvePuesto);
                    parameters.Add("@iCveUniversidad", tecnico.iCveUniversidad);
                    parameters.Add("@cVarianteLengua", tecnico.cVarianteLengua);
                    parameters.Add("@iCveEntidadFederativa_Univ", tecnico.iCveEntidadFederativa_Univ);
                    parameters.Add("@iCveEntidadFederativa_Part", tecnico.iCveEntidadFederativa_Part);
                    parameters.Add("@iCveMunicipio_Part", tecnico.iCveMunicipio_Part);
                    parameters.Add("@cPasswordHashed", sPassHashed);

                    var tecnicoResult = await connection.QueryFirstOrDefaultAsync<dynamic>(
                        "dbo.REDABI_ADD_V_DatosTecnico", 
                        parameters, 
                        commandType: CommandType.StoredProcedure
                    );
                    
                    return tecnicoResult != null ? 1 : 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear técnico: {ex.Message}", ex);
            }
        }
    }
}
