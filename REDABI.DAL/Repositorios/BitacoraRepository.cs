using Dapper;
using Microsoft.Data.SqlClient;
using REDABI.Model.DTO;
using REDABI.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios
{
    public class BitacoraRepository : IBitacoraRepository
    {
        private readonly string _connectionString;

        public BitacoraRepository()
        {
            _connectionString = ConnectionUtils.GetConnStr();
        }

        public async Task<List<CatTipoActividadBitacoraDTO>> ListarTiposActividad()
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<CatTipoActividadBitacoraDTO>(
                "dbo.SP_REDABI_Bitacora_ListarTiposActividad",
                commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<BitacoraActividadDTO>> ListarBitacoras(int? iCveEntidadFederativa, int? iCveMunicipio, int? iCveTecnico, int? iCveComunidad, int? iCveTipoActividad, DateTime? fechaInicio, DateTime? fechaFin)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<BitacoraActividadDTO>(
                "dbo.SP_REDABI_Bitacora_Listar",
                new { iCveEntidadFederativa, iCveMunicipio, iCveTecnico, iCveComunidad, iCveTipoActividad, fechaInicio, fechaFin },
                commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<BitacoraActividadDTO?> ObtenerBitacoraPorId(int iCveBitacora)
        {
            var result = await ListarBitacoras(null, null, null, null, null, null, null);
            return result.FirstOrDefault(b => b.iCveBitacora == iCveBitacora);
        }

        public async Task<int> InsertarBitacora(InsertarBitacoraDTO dto, string? fotoUrl, string? driveFileId)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<int>(
                "dbo.SP_REDABI_Bitacora_Insertar",
                new {
                    dto.iCveTecnico,
                    dto.iCveComunidad,
                    dto.iCveTipoActividad,
                    dto.cDescripcionActividad,
                    dto.iConteoHombres,
                    dto.iConteoMujeres,
                    fotoUrl,
                    driveFileId,
                    dto.cCoordenadasGPS,
                    dto.dFechaActividad,
                    dto.iCveUsuarioRegistro
                },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> ValidarBitacora(ValidarBitacoraDTO dto)
        {
            using var connection = new SqlConnection(_connectionString);
            int rows = await connection.ExecuteScalarAsync<int>(
                "dbo.SP_REDABI_Bitacora_Validar",
                new {
                    dto.iCveBitacora,
                    dto.cEstatusValidacion,
                    dto.cObservacionesEstatal,
                    dto.iCveUsuarioValidacion
                },
                commandType: CommandType.StoredProcedure);
            return rows > 0;
        }
    }
}
