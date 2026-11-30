using Dapper;
using Microsoft.Data.SqlClient;
using REDABI.Model.DTO;
using REDABI.Utility;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios
{
    public class SeguimientoVegetativoRepository : ISeguimientoVegetativoRepository
    {
        private readonly string _connectionString;

        public SeguimientoVegetativoRepository()
        {
            _connectionString = ConnectionUtils.GetConnStr();
        }

        public async Task<List<CatEtapaFenologicaDTO>> ListarEtapasFenologicas()
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<CatEtapaFenologicaDTO>(
                "dbo.SP_REDABI_ListarEtapasFenologicas",
                commandType: System.Data.CommandType.StoredProcedure
            );
            return result.ToList();
        }

        public async Task<List<SeguimientoVegetativoDTO>> ListarPorComunidad(int iCveComunidad)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<SeguimientoVegetativoDTO>(
                "dbo.SP_REDABI_ListarSeguimientoPorComunidad",
                new { iCveComunidad },
                commandType: System.Data.CommandType.StoredProcedure
            );
            return result.ToList();
        }

        public async Task<List<SeguimientoVegetativoDTO>> ListarPorProductor(int iCveProductor)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<SeguimientoVegetativoDTO>(
                "dbo.SP_REDABI_ListarSeguimientoPorProductor",
                new { iCveProductor },
                commandType: System.Data.CommandType.StoredProcedure
            );
            return result.ToList();
        }

        public async Task<int> InsertarSeguimiento(InsertarSeguimientoVegetativoDTO dto, string? fotoUrl, string? driveFileId)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<int>(
                "dbo.SP_REDABI_InsertarSeguimientoVegetativo",
                new {
                    dto.iCveComunidad,
                    dto.iCveProductor,
                    dto.iCveEtapaFenologica,
                    dto.cObservacionesAgronomicas,
                    fotoUrl,
                    driveFileId,
                    dto.cCoordenadasGPS,
                    dto.dFechaVisita,
                    dto.iCveUsuarioRegistro
                },
                commandType: System.Data.CommandType.StoredProcedure
            );
        }
    }
}
