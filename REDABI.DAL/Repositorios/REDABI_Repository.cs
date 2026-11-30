using AutoMapper;
using Dapper;
using Microsoft.Data.SqlClient;
using REDABI.DAL.DBContext;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Model;
using REDABI.Utility;
using System.Data;

namespace REDABI.DAL.Repositorios
{
    public class REDABI_Repository : IREDABI_Repository
    {
        private readonly IMapper _mapper;
        public REDABI_Repository(admin_REDABIContext dbContext, IMapper mapper)
        {
            _mapper = mapper;
        }

        public async Task<bool> REDABI_Actualizar_EstatusTecnico(V_DatosTecnicoDTO item)
        {
            bool resultado = false;
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    // Parámetros obligatorios
                    parameters.Add("@cCURP", item.cCURP);
                    parameters.Add("@iCveEstatusOperacion", item.iCveEstatusOperacion);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);
                    await connection.ExecuteAsync("dbo.REDABI_Actualizar_EstatusTecnico", parameters, commandType: CommandType.StoredProcedure);
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al actualizar técnico");
                throw;
            }

            return resultado;
        }

        public async Task<int> REDABI_ADD_V_DatosTecnico(V_DatosTecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    
                    // Generar Hash de la contraseña (CURP por defecto)
                    string sPassHashed = Encrypt.GetSHA256(item.cCURP);

                    var parameters = new DynamicParameters();
                    
                    // Datos Personales (requeridos)
                    parameters.Add("@cNombre", item.cNombre);
                    parameters.Add("@cPrimerApellido", item.cPrimerApellido);
                    parameters.Add("@cSegundoApellido", item.cSegundoApellido);
                    parameters.Add("@cCURP", item.cCURP);
                    parameters.Add("@cTelefono", item.cTelefono);
                    parameters.Add("@cEmail", item.cEmail);
                    parameters.Add("@cPasswordHashed", sPassHashed);
                    
                  
                    
                    // Ubicación y Clasificación
                    parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    parameters.Add("@iCveMunicipio", item.iCveMunicipio);
                    parameters.Add("@iCveTecnicoCargo", item.iCveTecnicoCargo);
                    
                    // Datos Académicos
                    parameters.Add("@iCvePerfilAcademico", item.iCvePerfilAcademico);
                    parameters.Add("@iCveGradoAcademico", item.iCveGradoAcademico);
                    parameters.Add("@iCveEstatusAcademico", item.iCveEstatusAcademico);
                    parameters.Add("@iCveUniversidad", item.iCveUniversidad);
                    parameters.Add("@cSedeLaboral", item.cSedeLaboral);
                    
                    // Datos de origen
                    parameters.Add("@iCveEntidadFederativa_Nacimiento", item.iCveEntidadFederativa_Nacimiento);
                    
                    // Lengua Indígena
                    parameters.Add("@bHablaLenguaIndigena", item.bHablaLenguaIndigena);
                    parameters.Add("@iCveLenguaIndigena", item.iCveLenguaIndigena);
                    parameters.Add("@iCveGrupoIndigena", item.iCveGrupoIndigena);
                    parameters.Add("@cVarianteLengua", item.cVarianteLengua);
                    
                    // Puesto y fecha
                    parameters.Add("@iCvePuesto", item.iCvePuesto);
                    parameters.Add("@dFechaIngreso", item.dFechaIngreso);
                    
                    // Estatus
                    parameters.Add("@iCveEstatusOperacion", item.iCveEstatusOperacion ?? 7);
                    
                    // Usuario de registro (auditoría)
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro);

                    var tecnicoResult = await connection.QueryFirstOrDefaultAsync<dynamic>("dbo.REDABI_ADD_V_DatosTecnico", parameters, commandType: CommandType.StoredProcedure);
                    
                    return tecnicoResult?.iCveTecnico ?? 0;
                }
            }
            catch (Exception ex)
            {
                // El SP lanzará RAISERROR si ya existe el técnico o usuario, lo cual capturará el Controller
                throw;
            }
        }

        public async Task<bool> REDABI_DarDeBajaTecnico(REDABI_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iCveUsuarioActualiza", item.iCveUsuarioUltimaActualizacion ?? item.iCveUsuarioRegistro);
                    parameters.Add("@cMotivoBaja", item.cMotivoBaja ?? "Baja administrativa");
                    await connection.ExecuteAsync("dbo.REDABI_DarDeBajaTecnico", parameters, commandType: CommandType.StoredProcedure);
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> REDABI_DeleteTecnicoEntidadMunicipioSecundario(REDABI_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveRegistro", dto.iCveRegistro);
                parameters.Add("@iCveUsuarioUltimaActualizacion", dto.iCveUsuarioUltimaActualizacion);
                var result = await connection.ExecuteAsync("dbo.REDABI_DeleteTecnicoEntidadMunicipioSecundario", parameters, commandType: CommandType.StoredProcedure);
                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en REDABI_DeleteTecnicoEntidadMunicipioSecundario", ex);
            }
        }

        public async Task<bool> REDABI_Editar_V_DatosTecnico(V_DatosTecnicoDTO item)
        {
            bool resultado = false;
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);
                    
                    // Parámetros opcionales
                    if (!string.IsNullOrEmpty(item.cNombre))
                        parameters.Add("@cNombre", item.cNombre);
                    if (!string.IsNullOrEmpty(item.cPrimerApellido))
                        parameters.Add("@cPrimerApellido", item.cPrimerApellido);
                    if (!string.IsNullOrEmpty(item.cSegundoApellido))
                        parameters.Add("@cSegundoApellido", item.cSegundoApellido);
                    if (!string.IsNullOrEmpty(item.cCURP))
                        parameters.Add("@cCURP", item.cCURP);
                    if (!string.IsNullOrEmpty(item.cTelefono))
                        parameters.Add("@cTelefono", item.cTelefono);
                    if (!string.IsNullOrEmpty(item.cEmail))
                        parameters.Add("@cEmail", item.cEmail);
                    if (item.iCveEntidadFederativa.HasValue)
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    if (item.iCveMunicipio.HasValue)
                        parameters.Add("@iCveMunicipio", item.iCveMunicipio);
                    if (item.iCveEntidadFederativa_Part.HasValue)
                        parameters.Add("@iCveEntidadFederativa_Part", item.iCveEntidadFederativa_Part);
                    if (item.iCveMunicipio_Part.HasValue)
                        parameters.Add("@iCveMunicipio_Part", item.iCveMunicipio_Part);
                    if (!string.IsNullOrEmpty(item.cLocalidad))
                        parameters.Add("@cLocalidad", item.cLocalidad);
                    if (!string.IsNullOrEmpty(item.cSedeLaboral))
                        parameters.Add("@cSedeLaboral", item.cSedeLaboral);
                    if (item.iCveTecnicoCargo.HasValue)
                        parameters.Add("@iCveTecnicoCargo", item.iCveTecnicoCargo);
                    if (item.iCvePerfilAcademico.HasValue)
                        parameters.Add("@iCvePerfilAcademico", item.iCvePerfilAcademico);
                    if (item.iCveGradoAcademico.HasValue)
                        parameters.Add("@iCveGradoAcademico", item.iCveGradoAcademico);
                    if (item.iCveEstatusAcademico.HasValue)
                        parameters.Add("@iCveEstatusAcademico", item.iCveEstatusAcademico);
                    if (item.dFechaIngreso.HasValue)
                        parameters.Add("@dFechaIngreso", item.dFechaIngreso);
                    if (item.bHablaLenguaIndigena.HasValue)
                        parameters.Add("@bHablaLenguaIndigena", item.bHablaLenguaIndigena);
                    if (item.iCveLenguaIndigena.HasValue)
                        parameters.Add("@iCveLenguaIndigena", item.iCveLenguaIndigena);
                    if (item.iCveGrupoIndigena.HasValue)
                        parameters.Add("@iCveGrupoIndigena", item.iCveGrupoIndigena);
                    if (!string.IsNullOrEmpty(item.cVarianteLengua))
                        parameters.Add("@cVarianteLengua", item.cVarianteLengua);
                    if (item.iCveEntidadFederativa_Nacimiento.HasValue)
                        parameters.Add("@iCveEntidadFederativa_Nacimiento", item.iCveEntidadFederativa_Nacimiento);
                    if (item.iCveEstatusOperacion.HasValue)
                        parameters.Add("@iCveEstatusOperacion", item.iCveEstatusOperacion);
                    if (item.iCvePuesto.HasValue)
                        parameters.Add("@iCvePuesto", item.iCvePuesto);
                    if (item.iCveUniversidad.HasValue)
                        parameters.Add("@iCveUniversidad", item.iCveUniversidad);
                    if (item.iCveEntidadFederativa_Univ.HasValue)
                        parameters.Add("@iCveEntidadFederativa_Univ", item.iCveEntidadFederativa_Univ);
                    
                    await connection.ExecuteAsync("dbo.REDABI_Editar_V_DatosTecnico", parameters, commandType: CommandType.StoredProcedure);
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al actualizar técnico");
                throw;
            }

            return resultado;
        }

        public async Task<List<REDABI_TecnicoEntidadMunicipioSecundarioDTO>?> REDABI_GetTecnicoEntidadesMunicipiosSecundarios(int iCveTecnico)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveTecnico", iCveTecnico);
                var result = await connection.QueryAsync<REDABI_TecnicoEntidadMunicipioSecundarioDTO>("dbo.REDABI_GetTecnicoEntidadesMunicipiosSecundarios", parameters, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en REDABI_GetTecnicoEntidadesMunicipiosSecundarios", ex);
            }
        }

        public async Task<int> REDABI_InsertTecnicoEntidadMunicipioSecundario(REDABI_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveTecnico", dto.iCveTecnico);
                parameters.Add("@iCveEntidadFederativa", dto.iCveEntidadFederativa);
                parameters.Add("@iCveMunicipio", dto.iCveMunicipio);
                parameters.Add("@iCveUsuarioRegistro", dto.iCveUsuarioRegistro);
                return await connection.ExecuteScalarAsync<int>("dbo.REDABI_InsertTecnicoEntidadMunicipioSecundario", parameters, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en REDABI_InsertTecnicoEntidadMunicipioSecundario", ex);
            }
        }

        public async Task<List<V_DatosTecnicoDTO>?> REDABI_Leer_Lista_V_DatosTecnico(REDABI_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    if (item.iCveEntidadFederativa.HasValue)
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    // Pasa los parámetros al método QueryAsync
                    var respuesta = await connection.QueryAsync<V_DatosTecnicoDTO>("dbo.REDABI_Leer_Lista_V_DatosTecnico", parameters, commandType: CommandType.StoredProcedure);
                    var resultadoUnico = respuesta.ToList(); // ⬅️ Tomar el único resultado
                    return resultadoUnico;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<List<V_DatosTecnico_ConteosDTO>?> REDABI_Leer_Lista_V_DatosTecnico_Conteos(REDABI_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    if (item.iCveEntidadFederativa.HasValue)
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    // Pasa los parámetros al método QueryAsync
                    var respuesta = await connection.QueryAsync<V_DatosTecnico_ConteosDTO>("dbo.REDABI_Leer_Lista_V_DatosTecnicoConteo", parameters, commandType: CommandType.StoredProcedure);
                    var resultadoUnico = respuesta.ToList(); // ⬅️ Tomar el único resultado
                    return resultadoUnico;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<V_DatosTecnicoDTO?> Leer_V_DatosTecnico(int iCveTecnico)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveTecnico", iCveTecnico);
                    var respuesta = await connection.QueryFirstOrDefaultAsync<V_DatosTecnicoDTO>("dbo.REDABI_Leer_V_DatosTecnico", parameters, commandType: CommandType.StoredProcedure);
                    return respuesta;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<REDABI_CatRegionEntidadDTO>> REDABI_Leer_Lista_CatRegionEntidad(int iCveEntidadFederativa)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa);
                    var respuesta = await connection.QueryAsync<REDABI_CatRegionEntidadDTO>("dbo.REDABI_Leer_Lista_CatRegionEntidad", parameters, commandType: CommandType.StoredProcedure);
                    return respuesta.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> REDABI_ReincorporarTecnico(REDABI_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro);
                    await connection.ExecuteAsync("dbo.REDABI_ReincorporarTecnico", parameters, commandType: CommandType.StoredProcedure);
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> REDABI_UpdateTecnicoEntidadMunicipioSecundario(REDABI_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveRegistro", dto.iCveRegistro);
                parameters.Add("@iCveTecnico", dto.iCveTecnico);
                parameters.Add("@iCveEntidad", dto.iCveEntidadFederativa);
                parameters.Add("@iCveMunicipio", dto.iCveMunicipio);
                parameters.Add("@iCveUsuarioUltimaActualizacion", dto.iCveUsuarioUltimaActualizacion);
                var result = await connection.ExecuteAsync("dbo.REDABI_UpdateTecnicoEntidadMunicipioSecundario", parameters, commandType: CommandType.StoredProcedure);
                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en REDABI_UpdateTecnicoEntidadMunicipioSecundario", ex);
            }
        }

        public async Task<bool> REDABI_ValidarTecnico(REDABI_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);
                    await connection.ExecuteAsync("dbo.REDABI_ValidarTecnico", parameters, commandType: CommandType.StoredProcedure);
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<List<REDABI_CatCargoTecnicoDTO>> REDABI_Leer_Lista_CatCargoTecnico(bool? bActivo = null)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@bActivo", bActivo);
            var respuesta = await connection.QueryAsync<REDABI_CatCargoTecnicoDTO>("dbo.REDABI_Leer_Lista_CatCargoTecnico", parameters, commandType: CommandType.StoredProcedure);
            return respuesta.ToList();
        }

        public async Task<List<REDABI_CatCategoriaCultivoDTO>> REDABI_Leer_Lista_CatCategoriaCultivo(bool? bActivo = null)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@bActivo", bActivo);
            var respuesta = await connection.QueryAsync<REDABI_CatCategoriaCultivoDTO>("dbo.REDABI_Leer_Lista_CatCategoriaCultivo", parameters, commandType: CommandType.StoredProcedure);
            return respuesta.ToList();
        }

        public async Task<List<REDABI_CatGrupoIndigenaDTO>> REDABI_Leer_Lista_CatGrupoIndigena()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var respuesta = await connection.QueryAsync<REDABI_CatGrupoIndigenaDTO>("dbo.REDABI_Leer_Lista_CatGrupoIndigena", commandType: CommandType.StoredProcedure);
            return respuesta.ToList();
        }

        public async Task<List<REDABI_CatLenguaIndigenaDTO>> REDABI_Leer_Lista_CatLenguaIndigena()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var respuesta = await connection.QueryAsync<REDABI_CatLenguaIndigenaDTO>("dbo.REDABI_Leer_Lista_CatLenguaIndigena", commandType: CommandType.StoredProcedure);
            return respuesta.ToList();
        }

        public async Task<List<REDABI_CatCultivoSistemaDTO>> REDABI_Leer_Lista_CatCultivoSistema(int iCveCategoriaCultivo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveCategoriaCultivo", iCveCategoriaCultivo);
            var respuesta = await connection.QueryAsync<REDABI_CatCultivoSistemaDTO>("dbo.REDABI_Leer_Lista_CatCultivoSistema", parameters, commandType: CommandType.StoredProcedure);
            return respuesta.ToList();
        }

        public async Task<List<REDABI_CatCultivoSistemaDTO>> REDABI_Leer_Lista_CatCultivoSistemaCompleto()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var respuesta = await connection.QueryAsync<REDABI_CatCultivoSistemaDTO>("dbo.REDABI_Leer_Lista_CatCultivoSistemaCompleto", commandType: CommandType.StoredProcedure);
            return respuesta.ToList();
        }

        public async Task<List<CatEntidadFederativaDTO>?> Leer_CatEntidadFederativa()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var respuesta = await connection.QueryAsync<CatEntidadFederativaDTO>("dbo.Leer_CatEntidadFederativa", commandType: CommandType.StoredProcedure);
            return respuesta.ToList();
        }

        public async Task<List<CatMunicipioDTO>?> Leer_CatMunicipios(int iCveEntidadFederativa)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa);
            var respuesta = await connection.QueryAsync<CatMunicipioDTO>("dbo.Leer_CatMunicipios", parameters, commandType: CommandType.StoredProcedure);
            return respuesta.ToList();
        }

        public async Task<List<Cat_PerfilAcademicoDTO>> Leer_Cat_PerfilAcademico()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var respuesta = await connection.QueryAsync<Cat_PerfilAcademicoDTO>("dbo.Leer_Cat_PerfilAcademico", commandType: CommandType.StoredProcedure);
            return respuesta.ToList();
        }
        public async Task<List<REDABI_CatSexoDTO>> REDABI_Leer_Lista_CatSexo()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@bActivo", true);
            var result = await connection.QueryAsync<REDABI_CatSexoDTO>("dbo.REDABI_Leer_Lista_CatSexo", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<REDABI_CatGradoAcademicoDTO>> REDABI_Leer_Lista_CatGradoAcademico()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@bActivo", true);
            var result = await connection.QueryAsync<REDABI_CatGradoAcademicoDTO>("dbo.REDABI_Leer_Lista_CatGradoAcademico", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<REDABI_CatEstatusAcademicoDTO>> REDABI_Leer_Lista_CatEstatusAcademico()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@bActivo", true);
            var result = await connection.QueryAsync<REDABI_CatEstatusAcademicoDTO>("dbo.REDABI_Leer_Lista_CatEstatusAcademico", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<REDABI_CatCicloProductivoDTO>> REDABI_Leer_Lista_CatCicloProductivo(bool? bActivo = null)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@bActivo", bActivo);
                var result = await connection.QueryAsync<REDABI_CatCicloProductivoDTO>(
                    "dbo.REDABI_Leer_Lista_CatCicloProductivo",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return result.ToList();
            }
            catch (SqlException)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TableName", "REDABI_CatCicloProductivo");
                var result = await connection.QueryAsync<REDABI_CatCicloProductivoDTO>(
                    "dbo.REDABI_Cat_Simple_List",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                if (bActivo.HasValue)
                {
                    return result.Where(x => x.bActivo == bActivo.Value).ToList();
                }
                return result.ToList();
            }
        }

        // ================ Dashboard SPs ================
        public async Task<REDABI_DashboardGeneralDTO?> REDABI_Inicio_DashboardGeneral(int? iCveEntidadFederativa)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa);
                var result = await connection.QueryFirstOrDefaultAsync<REDABI_DashboardGeneralDTO>("dbo.REDABI_Inicio_DashboardGeneral", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<REDABI_DashboardDetalleDTO>> REDABI_Inicio_DashboardDetalle(int? iCveEntidadFederativa)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa);
                var result = await connection.QueryAsync<REDABI_DashboardDetalleDTO>("dbo.REDABI_Inicio_DashboardDetalle", parameters, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<REDABI_DashboardDetalleTecnicosDTO>> REDABI_Inicio_DashboardDetalleTecnicos(int iCveEntidadFederativa)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa);
                var result = await connection.QueryAsync<REDABI_DashboardDetalleTecnicosDTO>("dbo.REDABI_Inicio_DashboardDetalleTecnicos", parameters, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Pasa por la función de requisitos de cada técnico: ~55 s a nivel nacional.
        public async Task<REDABI_DashboardConteosReportesDTO?> REDABI_Inicio_ConteosReportes(int? iCveEntidadFederativa)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa);
            return await connection.QueryFirstOrDefaultAsync<REDABI_DashboardConteosReportesDTO>(
                "dbo.REDABI_Inicio_ConteosReportes", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 300);
        }

        // Un resultado del SP = una hoja del Excel; las llaves de cada fila son los encabezados.
        public async Task<List<List<dynamic>>> REDABI_Inicio_Reporte(string cProcedimiento, int? iCveEntidadFederativa)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa);
            using var multi = await connection.QueryMultipleAsync(
                cProcedimiento, parameters, commandType: CommandType.StoredProcedure, commandTimeout: 300);
            var hojas = new List<List<dynamic>>();
            while (!multi.IsConsumed)
            {
                hojas.Add((await multi.ReadAsync<dynamic>()).AsList());
            }
            return hojas;
        }

        // ==================== CRUD CATÁLOGOS ====================

        public async Task<bool> REDABI_CatCargoTecnico_Upsert(REDABI_CatCargoTecnicoDTO item)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveCargoTecnico", item.iCveCargoTecnico);
                parameters.Add("@cDescCargoTecnico", item.cDescCargoTecnico);
                parameters.Add("@bActivo", item.bActivo);
                await connection.ExecuteAsync("dbo.REDABI_CatCargoTecnico_Upsert", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<bool> REDABI_CatCategoriaCultivo_Upsert(REDABI_CatCategoriaCultivoDTO item)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveCategoriaCultivo", item.iCveCategoriaCultivo);
                parameters.Add("@cDescCategoriaCultivo", item.cDescCategoriaCultivo);
                parameters.Add("@bActivo", item.bActivo);
                await connection.ExecuteAsync("dbo.REDABI_CatCategoriaCultivo_Upsert", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<bool> REDABI_CatCultivoSistema_Upsert(REDABI_CatCultivoSistemaDTO item)
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@iCveCultivoSistema", item.iCveCultivoSistema);
                parameters.Add("@iCveCategoriaCultivo", item.iCveCategoriaCultivo);
                parameters.Add("@cDescCultivoSistema", item.cDescCultivoSistema);
                parameters.Add("@bActivo", item.bActivo);
                var rows = await connection.ExecuteAsync("dbo.REDABI_CatCultivoSistema_Upsert", parameters, commandType: CommandType.StoredProcedure);
                return rows > 0;
            }
        }

        public async Task<bool> REDABI_CatPerfilAcademico_Upsert(Cat_PerfilAcademicoDTO item)
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@iCvePerfilAcademico", item.iCvePerfilAcademico);
                parameters.Add("@cDescPerfilAcademico", item.cDescPerfilAcademico);
                parameters.Add("@bActivo", item.bActivo);
                var rows = await connection.ExecuteAsync("dbo.REDABI_CatPerfilAcademico_Upsert", parameters, commandType: CommandType.StoredProcedure);
                return rows > 0;
            }
        }
        public async Task<List<REDABI_CatPuestoDTO>> REDABI_Leer_Lista_CatPuesto(bool? bActivo = null)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@bActivo", bActivo);
            var result = await connection.QueryAsync<REDABI_CatPuestoDTO>("dbo.REDABI_Leer_Lista_CatPuesto", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> REDABI_CatPuesto_Upsert(REDABI_CatPuestoDTO item)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@iCvePuesto", item.iCvePuesto);
                parameters.Add("@cDescPuesto", item.cDescPuesto);
                parameters.Add("@bActivo", item.bActivo);
                await connection.ExecuteAsync("dbo.REDABI_CatPuesto_Upsert", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<List<REDABI_CatUniversidadDTO>> REDABI_Leer_Lista_CatUniversidad(int? iCveEntidadFederativa = null, bool? bActivo = null)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa);
            parameters.Add("@bActivo", bActivo);
            var result = await connection.QueryAsync<REDABI_CatUniversidadDTO>("dbo.REDABI_Leer_Lista_CatUniversidad", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> REDABI_CatUniversidad_Upsert(REDABI_CatUniversidadDTO item)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveUniversidad", item.iCveUniversidad);
                parameters.Add("@cDescUniversidad", item.cDescUniversidad);
                parameters.Add("@cRazonSocial", item.cRazonSocial);
                parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                parameters.Add("@bActivo", item.bActivo);
                await connection.ExecuteAsync("dbo.REDABI_CatUniversidad_Upsert", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<bool> REDABI_SeedUniversidades(string csvPath)
        {
            if (!File.Exists(csvPath)) return false;

            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Read lines with Latin1 encoding to handle special characters correctly if they are encoded that way
                var lines = File.ReadAllLines(csvPath, System.Text.Encoding.GetEncoding("ISO-8859-1"));

                foreach (var line in lines.Skip(1)) // Skip header
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    // The CSV format is: Nombre de la Unidad Económica, Razón social, Clave entidad, Entidad federativa
                    // Caution: Some fields might contain commas. A real CSV parser would be better, but we'll try a simple split first.
                    // If the CSV has quotes, we should handle them.
                    var parts = line.Split(',');
                    if (parts.Length >= 3)
                    {
                        var cDesc = parts[0].Trim();
                        var cRazon = parts[1].Trim();
                        if (int.TryParse(parts[2].Trim(), out int iCveEnt))
                        {
                            var parameters = new DynamicParameters();
                            parameters.Add("@iCveUniversidad", null);
                            parameters.Add("@cDescUniversidad", cDesc);
                            parameters.Add("@cRazonSocial", cRazon);
                            parameters.Add("@iCveEntidadFederativa", iCveEnt);
                            parameters.Add("@bActivo", true);
                            await connection.ExecuteAsync("dbo.REDABI_CatUniversidad_Upsert", parameters, transaction: transaction, commandType: CommandType.StoredProcedure);
                        }
                    }
                }

                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public async Task<List<REDABI_Tecnico_UbicacionAdicionalDTO>> REDABI_Leer_Lista_UbicacionesAdicionales(int iCveTecnico)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveTecnico", iCveTecnico);
            var res = await connection.QueryAsync<REDABI_Tecnico_UbicacionAdicionalDTO>("dbo.REDABI_Leer_Lista_UbicacionesAdicionales", parameters, commandType: CommandType.StoredProcedure);
            return res.ToList();
        }

        public async Task<bool> REDABI_Upsert_UbicacionAdicional(REDABI_Tecnico_UbicacionAdicionalDTO item)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveTecnicoUbicacion", item.iCveTecnicoUbicacion);
                parameters.Add("@iCveTecnico", item.iCveTecnico);
                parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                parameters.Add("@iCveMunicipio", item.iCveMunicipio);
                parameters.Add("@cLocalidad", item.cLocalidad);
                parameters.Add("@cNombreComunidadMilpera", item.cNombreComunidadMilpera);
                parameters.Add("@iNumeroProductores", item.iNumeroProductores);
                parameters.Add("@bActivo", item.bActivo);
                parameters.Add("@iCveUsuario", item.iCveUsuario);
                await connection.ExecuteAsync("dbo.REDABI_Upsert_UbicacionAdicional", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<bool> REDABI_Eliminar_UbicacionAdicional(int iCveTecnicoUbicacion)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveTecnicoUbicacion", iCveTecnicoUbicacion);
            await connection.ExecuteAsync("dbo.REDABI_Eliminar_UbicacionAdicional", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        // Productor / Conteos via SP moved to repository
        public async Task<REDABI_DashboardConteosDTO?> REDABI_Dashboard_Conteos_Nacionales()
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var result = await connection.QueryFirstOrDefaultAsync<REDABI_DashboardConteosDTO>("dbo.REDABI_Dashboard_Conteos_Nacionales", commandType: CommandType.StoredProcedure);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> REDABI_GuardarProductor(REDABI_Productor item)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveProductor", item.iCveProductor);
                parameters.Add("@cCURP", item.cCURP);
                parameters.Add("@cNombre", item.cNombre);
                parameters.Add("@cPrimerApellido", item.cPrimerApellido);
                parameters.Add("@cSegundoApellido", item.cSegundoApellido ?? (object)DBNull.Value);
                parameters.Add("@iCveTecnico", item.iCveComunidadNavigation?.iCveTecnico ?? 0);
                parameters.Add("@iCveUsuario", item.iCveUsuarioRegistro);

                var tecnicoResult = await connection.QueryFirstOrDefaultAsync<dynamic>("dbo.REDABI_GuardarProductor", parameters, commandType: CommandType.StoredProcedure);
                return tecnicoResult?.iCveProductor ?? 0;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> REDABI_EliminarProductor(int iCveProductor, int iCveUsuarioBaja)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveProductor", iCveProductor);
                parameters.Add("@iCveUsuarioBaja", iCveUsuarioBaja);
                var result = await connection.ExecuteAsync("dbo.REDABI_EliminarProductor", parameters, commandType: CommandType.StoredProcedure);
                return result > 0;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<dynamic>> Leer_Lista_Errores()
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var result = await connection.QueryAsync<dynamic>("dbo.REDABI_SP_LeerErrores", commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
            catch
            {
                return new List<dynamic>();
            }
        }

        public async Task<List<REDABI_ConfiguracionSistemaDTO>> REDABI_ConfiguracionSistema_Listar()
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var result = await connection.QueryAsync<REDABI_ConfiguracionSistemaDTO>(
                    "dbo.REDABI_ConfiguracionSistema_Listar",
                    commandType: CommandType.StoredProcedure
                );
                return result.ToList();
            }
            catch
            {
                return new List<REDABI_ConfiguracionSistemaDTO>();
            }
        }

        public async Task<REDABI_ConfiguracionSistemaDTO?> REDABI_ConfiguracionSistema_ObtenerPorClave(string cClave)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@cClave", cClave);
                return await connection.QueryFirstOrDefaultAsync<REDABI_ConfiguracionSistemaDTO>(
                    "dbo.REDABI_ConfiguracionSistema_ObtenerPorClave",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> REDABI_ConfiguracionSistema_Upsert(REDABI_ConfiguracionSistemaDTO item, int? iCveUsuario = null)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("@cClave", item.cClave);
                parameters.Add("@cValor", item.cValor);
                parameters.Add("@cTipoDato", item.cTipoDato ?? "STRING");
                parameters.Add("@cDescripcion", item.cDescripcion);
                parameters.Add("@bModificablePorAdmin", item.bModificablePorAdmin);
                parameters.Add("@iCveUsuario", iCveUsuario);

                var result = await connection.ExecuteAsync(
                    "dbo.REDABI_ConfiguracionSistema_Upsert",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return result > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}

