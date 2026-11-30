using Dapper;
using Microsoft.Extensions.Configuration;
using REDABI.DTO;
using REDABI.Model.DTO;
using REDABI.Utility;
using System.Data;
using Microsoft.Data.SqlClient;


namespace REDABI.DAL.Repositorios
{
    public class DocumentosRepository : IDocumentosRepository
    {
        private readonly string _connectionString;

        public DocumentosRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("cadenaSQL");
        }

        public async Task<List<REDABI_Productor_DocumentoDTO>> ListarDocumentosProductor(int iCveProductor)
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@iCveProductor", iCveProductor);

                var result = await connection.QueryAsync<REDABI_Productor_DocumentoDTO>(
                    "REDABI_Productor_Documento_Listar",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<REDABI_CatTipoDocumentoDTO>> ListarTiposDocumento()
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var result = await connection.QueryAsync<REDABI_CatTipoDocumentoDTO>(
                    "REDABI_CatTipoDocumento_Listar",
                    commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<int> InsertarDocumentoProductor(int iCveProductor, int iCveTipoDocumento, string cGoogleDriveFileId, string cNombreOriginalArchivo, int iCveUsuarioRegistro)
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@iCveProductor", iCveProductor);
                parameters.Add("@iCveTipoDocumento", iCveTipoDocumento);
                parameters.Add("@cGoogleDriveFileId", cGoogleDriveFileId);
                parameters.Add("@cNombreOriginalArchivo", cNombreOriginalArchivo);
                parameters.Add("@iCveUsuarioRegistro", iCveUsuarioRegistro);

                var result = await connection.QuerySingleAsync<int>(
                    "REDABI_Productor_Documento_Insertar",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result;
            }
        }

        public async Task EliminarDocumentoProductor(int iCveProductorDocumento)
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@iCveProductorDocumento", iCveProductorDocumento);

                await connection.ExecuteAsync(
                    "REDABI_Productor_Documento_Eliminar",
                    parameters,
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<REDABI_SembrandoVida_CartaFirmadaRespuestaDTO> ObtenerCartaSembrandoVida(int iCveProductor)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProductor", iCveProductor);

            var row = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.REDABI_SembrandoVida_Carta_Obtener", parameters, commandType: CommandType.StoredProcedure);

            if (row == null)
            {
                return new REDABI_SembrandoVida_CartaFirmadaRespuestaDTO { bEnLista = false, carta = null };
            }

            bool bEnLista = (bool)row.bEnLista;
            REDABI_SembrandoVida_CartaFirmadaDetalleDTO? carta = null;

            if (row.iCveCartaFirmada != null)
            {
                carta = new REDABI_SembrandoVida_CartaFirmadaDetalleDTO
                {
                    iCveCartaFirmada = (int)row.iCveCartaFirmada,
                    cFileId = (string)row.cFileId,
                    cNombreArchivo = (string)row.cNombreArchivo,
                    dFechaRegistro = (DateTime?)row.dFechaRegistro,
                    cUsuarioRegistro = (string)row.cUsuarioRegistro
                };
            }

            return new REDABI_SembrandoVida_CartaFirmadaRespuestaDTO
            {
                bEnLista = bEnLista,
                carta = carta
            };
        }

        public async Task<int> GuardarCartaSembrandoVida(int iCveProductor, string cFileId, string cNombreArchivo, int iCveUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProductor", iCveProductor);
            parameters.Add("@cFileId", cFileId);
            parameters.Add("@cNombreArchivo", cNombreArchivo);
            parameters.Add("@iCveUsuario", iCveUsuario);

            return await connection.ExecuteScalarAsync<int>(
                "dbo.REDABI_SembrandoVida_Carta_Guardar", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> EliminarCartaSembrandoVida(int iCveCartaFirmada, int iCveUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveCartaFirmada", iCveCartaFirmada);
            parameters.Add("@iCveUsuario", iCveUsuario);

            var filas = await connection.ExecuteScalarAsync<int>(
                "dbo.REDABI_SembrandoVida_Carta_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return filas > 0;
        }

        public async Task<List<REDABI_SembrandoVida_DocumentoSuspensionDTO>> ListarSuspensionSembrandoVida(int iCveComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);

            var result = await connection.QueryAsync<REDABI_SembrandoVida_DocumentoSuspensionDTO>(
                "dbo.REDABI_SembrandoVida_Suspension_Lista", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<REDABI_SembrandoVida_DocumentoSuspensionArchivoDTO?> ObtenerSuspensionSembrandoVida(int iCveDocumentoSuspension)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveDocumentoSuspension", iCveDocumentoSuspension);

            return await connection.QueryFirstOrDefaultAsync<REDABI_SembrandoVida_DocumentoSuspensionArchivoDTO>(
                "dbo.REDABI_SembrandoVida_Suspension_Obtener", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> GuardarSuspensionSembrandoVida(int iCveProductor, int iTipoDocumento, string cFileId, string cNombreArchivo, int iCveUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProductor", iCveProductor);
            parameters.Add("@iTipoDocumento", iTipoDocumento);
            parameters.Add("@cFileId", cFileId);
            parameters.Add("@cNombreArchivo", cNombreArchivo);
            parameters.Add("@iCveUsuario", iCveUsuario);

            return await connection.ExecuteScalarAsync<int>(
                "dbo.REDABI_SembrandoVida_Suspension_Guardar", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> EliminarSuspensionSembrandoVida(int iCveDocumentoSuspension, int iCveUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveDocumentoSuspension", iCveDocumentoSuspension);
            parameters.Add("@iCveUsuario", iCveUsuario);

            var filas = await connection.ExecuteScalarAsync<int>(
                "dbo.REDABI_SembrandoVida_Suspension_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return filas > 0;
        }

        public async Task<List<REDABI_Comunidad_DocumentoDTO>> ListarDocumentosComunidad(int iCveComunidad)
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@iCveComunidad", iCveComunidad);

                var result = await connection.QueryAsync<REDABI_Comunidad_DocumentoDTO>(
                    "REDABI_Comunidad_Documento_Listar",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<REDABI_CatTipoDocumentoComunidadDTO>> ListarTiposDocumentoComunidad()
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var result = await connection.QueryAsync<REDABI_CatTipoDocumentoComunidadDTO>(
                    "REDABI_CatTipoDocumentoComunidad_Listar",
                    commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<int> InsertarDocumentoComunidad(int iCveComunidad, int iCveTipoDocumentoComunidad, string cGoogleDriveFileId, string cNombreOriginalArchivo, int iCveUsuarioRegistro)
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@iCveComunidad", iCveComunidad);
                parameters.Add("@iCveTipoDocumentoComunidad", iCveTipoDocumentoComunidad);
                parameters.Add("@cGoogleDriveFileId", cGoogleDriveFileId);
                parameters.Add("@cNombreOriginalArchivo", cNombreOriginalArchivo);
                parameters.Add("@iCveUsuarioRegistro", iCveUsuarioRegistro);

                var result = await connection.QuerySingleAsync<int>(
                    "REDABI_Comunidad_Documento_Insertar",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result;
            }
        }

        public async Task EliminarDocumentoComunidad(int iCveComunidadDocumento)
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@iCveComunidadDocumento", iCveComunidadDocumento);

                await connection.ExecuteAsync(
                    "REDABI_Comunidad_Documento_Eliminar",
                    parameters,
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<REDABI_DashboardRastreoDTO> ObtenerRastreoDocumental(int? iCveTecnico, int? iCveEntidadFederativa, int? iCveComunidad, int? iCveZona = null)
        {
            var result = new REDABI_DashboardRastreoDTO();
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@iCveTecnico", iCveTecnico);
                parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa);
                parameters.Add("@iCveComunidad", iCveComunidad);
                parameters.Add("@iCveZona", iCveZona);

                using (var multi = await connection.QueryMultipleAsync(
                    "REDABI_Rastreo_Documental",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 180))
                {
                    result.Comunidades = (await multi.ReadAsync<REDABI_RastreoComunidadDTO>()).ToList();
                    result.Productores = (await multi.ReadAsync<REDABI_RastreoProductorDTO>()).ToList();
                }

                return result;
            }
        }

        public async Task<List<REDABI_CatZonaDTO>> ListarZonasEstado(int idEntidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            var sqlZonas = @"
                SELECT z.iCveZona, z.cZona, z.iCveEntidadFederativa
                FROM dbo.REDABI_CatZona z
                WHERE z.iCveEntidadFederativa = @idEntidad AND z.bActivo = 1
                ORDER BY z.cZona;";
            var zonas = (await connection.QueryAsync<REDABI_CatZonaDTO>(sqlZonas, new { idEntidad })).ToList();

            var sqlTecnicos = @"
                SELECT tz.iCveZona, tz.iCveTecnico
                FROM dbo.REDABI_TecnicoZona tz
                INNER JOIN dbo.REDABI_CatZona z ON z.iCveZona = tz.iCveZona
                WHERE z.iCveEntidadFederativa = @idEntidad AND tz.bActivo = 1 AND z.bActivo = 1;";
            var tecZonas = await connection.QueryAsync<(int iCveZona, int iCveTecnico)>(sqlTecnicos, new { idEntidad });

            var map = tecZonas.GroupBy(x => x.iCveZona).ToDictionary(g => g.Key, g => g.Select(x => x.iCveTecnico).ToList());
            foreach (var z in zonas)
            {
                if (map.TryGetValue(z.iCveZona, out var tecs))
                {
                    z.iCveTecnicos = tecs;
                }
            }

            return zonas;
        }

        public async Task<bool> ValidarDocumentoProductor(int iCveProductorDocumento, bool? bValidado, int iCveUsuarioValidacion, string cObservacionesValidacion, string cTipoValidacion)
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@iCveProductorDocumento", iCveProductorDocumento);
                parameters.Add("@bValidado", bValidado);
                parameters.Add("@iCveUsuarioValidacion", iCveUsuarioValidacion);
                parameters.Add("@cObservacionesValidacion", cObservacionesValidacion);
                parameters.Add("@cTipoValidacion", cTipoValidacion);

                await connection.ExecuteAsync(
                    "REDABI_Productor_Documento_Validar",
                    parameters,
                    commandType: CommandType.StoredProcedure);
                return true;
            }
        }

        public async Task<bool> ValidarDocumentoComunidad(int iCveComunidadDocumento, bool? bValidado, int iCveUsuarioValidacion, string cObservacionesValidacion, string cTipoValidacion)
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@iCveComunidadDocumento", iCveComunidadDocumento);
                parameters.Add("@bValidado", bValidado);
                parameters.Add("@iCveUsuarioValidacion", iCveUsuarioValidacion);
                parameters.Add("@cObservacionesValidacion", cObservacionesValidacion);
                parameters.Add("@cTipoValidacion", cTipoValidacion);

                await connection.ExecuteAsync(
                    "REDABI_Comunidad_Documento_Validar",
                    parameters,
                    commandType: CommandType.StoredProcedure);
                return true;
            }
        }

        private static (string folderIdProductor, string folderIdComunidad)? _cachedDriveConfig = null;
        private static DateTime _cacheExpiration = DateTime.MinValue;
        private static readonly object _cacheLock = new object();

        public async Task<(string folderIdProductor, string folderIdComunidad)> ObtenerCarpetasDriveActivas()
        {
            lock (_cacheLock)
            {
                if (_cachedDriveConfig.HasValue && DateTime.UtcNow < _cacheExpiration)
                {
                    return _cachedDriveConfig.Value;
                }
            }

            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    var config = await connection.QueryFirstOrDefaultAsync<dynamic>(
                        "dbo.REDABI_SP_ObtenerConfiguracionDriveActiva",
                        commandType: CommandType.StoredProcedure);

                    if (config != null && config.cFolderIdProductor != null && config.cFolderIdComunidad != null)
                    {
                        var result = ((string)config.cFolderIdProductor, (string)config.cFolderIdComunidad);
                        lock (_cacheLock)
                        {
                            _cachedDriveConfig = result;
                            _cacheExpiration = DateTime.UtcNow.AddHours(1);
                        }
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al consultar REDABI_CatConfiguracionDrive: {ex.Message}");
            }

            // Fallback por defecto a la Unidad 3
            return ("1iBPI13vHrp0X5RE3CEwjCRiJqsA7s4lA", "1kC3Znyd2wNRashnFTWl-NueLKn5ya7_j");
        }

        public async Task<List<ConfiguracionDriveDTO>> ListarConfiguracionesDrive()
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var result = await connection.QueryAsync<ConfiguracionDriveDTO>(
                    "dbo.REDABI_SP_ListarConfiguracionesDrive",
                    commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<bool> ActivarNuevaConfiguracionDrive(NuevaConfiguracionDriveDTO dto)
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@cNombreUnidad", dto.cNombreUnidad);
                parameters.Add("@cDriveId", dto.cDriveId);
                parameters.Add("@cFolderIdProductor", dto.cFolderIdProductor);
                parameters.Add("@cFolderIdComunidad", dto.cFolderIdComunidad);
                parameters.Add("@cObservaciones", dto.cObservaciones);

                await connection.ExecuteAsync(
                    "dbo.REDABI_SP_ActivarNuevaConfiguracionDrive",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                // Renovar inmediatamente la memoria caché en RAM
                lock (_cacheLock)
                {
                    _cachedDriveConfig = (dto.cFolderIdProductor, dto.cFolderIdComunidad);
                    _cacheExpiration = DateTime.UtcNow.AddHours(1);
                }

                return true;
            }
        }

        public async Task<int> UpsertConfiguracionDrive(ConfiguracionDriveDTO dto)
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@iCveConfiguracionDrive", dto.iCveConfiguracionDrive);
                parameters.Add("@cNombreUnidad", dto.cNombreUnidad);
                parameters.Add("@cDriveId", dto.cDriveId);
                parameters.Add("@cFolderIdProductor", dto.cFolderIdProductor);
                parameters.Add("@cFolderIdComunidad", dto.cFolderIdComunidad);
                parameters.Add("@bActivo", dto.bActivo);
                parameters.Add("@cObservaciones", dto.cObservaciones);

                var id = await connection.QuerySingleAsync<int>(
                    "dbo.REDABI_SP_UpsertConfiguracionDrive",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                // Si esta unidad quedó como activa, renovar inmediatamente la caché en RAM
                if (dto.bActivo)
                {
                    lock (_cacheLock)
                    {
                        _cachedDriveConfig = (dto.cFolderIdProductor, dto.cFolderIdComunidad);
                        _cacheExpiration = DateTime.UtcNow.AddHours(1);
                    }
                }

                return id;
            }
        }

        public async Task<bool> MarcarComunidadCompleto(int iCveComunidad, bool bCompleto)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);
            parameters.Add("@bCompleto", bCompleto);
            var res = await connection.ExecuteScalarAsync<int>(
                "dbo.REDABI_Comunidad_MarcarCompleta",
                parameters,
                commandType: CommandType.StoredProcedure);
            return res > 0;
        }

        public async Task<bool> EsEdicionPermitida(int? iCveComunidad, string cObjeto, int iCveObjeto, int? iCveTipoDocumento = null)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);
            parameters.Add("@cObjeto", cObjeto);
            parameters.Add("@iCveObjeto", iCveObjeto);
            parameters.Add("@iCveTipoDocumento", iCveTipoDocumento);

            return await connection.ExecuteScalarAsync<bool>(
                "dbo.REDABI_PrimeraRevision_VerificarEdicionPermitida",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> EsEdicionPermitidaDocComunidad(int iCveComunidadDocumento)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidadDocumento", iCveComunidadDocumento);

            return await connection.ExecuteScalarAsync<bool>(
                "dbo.REDABI_PrimeraRevision_VerificarEdicionDocComunidad",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> EsEdicionPermitidaDocProductor(int iCveProductorDocumento)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProductorDocumento", iCveProductorDocumento);

            return await connection.ExecuteScalarAsync<bool>(
                "dbo.REDABI_PrimeraRevision_VerificarEdicionDocProductor",
                parameters,
                commandType: CommandType.StoredProcedure);
        }
    }
}
