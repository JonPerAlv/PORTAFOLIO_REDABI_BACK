using Dapper;
using Microsoft.Data.SqlClient;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios
{
    public class ModulosInnovacionRepository : IModulosInnovacionRepository
    {
        public async Task<List<REDABI_ModulosInnovacionDTO>> ListaPorComunidad(int iCveComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);
            var result = await connection.QueryAsync<REDABI_ModulosInnovacionDTO>(
                "dbo.REDABI_ModulosInnovacion_ListaPorComunidad", parameters, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        public async Task<REDABI_ModulosInnovacionDTO?> Detalle(int id)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveModulo", id);
            return await connection.QueryFirstOrDefaultAsync<REDABI_ModulosInnovacionDTO>(
                "dbo.REDABI_ModulosInnovacion_Detalle", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<REDABI_ModulosInnovacionDTO> Crear(REDABI_ModulosInnovacionDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", modelo.iCveComunidad);
            parameters.Add("@cNombreModulo", modelo.cNombreModulo);
            parameters.Add("@iCveEntidadFederativa", modelo.iCveEntidadFederativa);
            parameters.Add("@iCveMunicipio", modelo.iCveMunicipio);
            parameters.Add("@cLocalidad", modelo.cLocalidad);
            parameters.Add("@dLatitud", modelo.dLatitud);
            parameters.Add("@dLongitud", modelo.dLongitud);
            parameters.Add("@dSuperficie", modelo.dSuperficie);
            parameters.Add("@iCveTipoSuelo", modelo.iCveTipoSuelo);
            parameters.Add("@iCveRegimenHidrico", modelo.iCveRegimenHidrico);
            parameters.Add("@cVariedadesTrabajadas", modelo.cVariedadesTrabajadas);
            parameters.Add("@iCveUsuarioRegistro", modelo.iCveUsuarioRegistro);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.REDABI_ModulosInnovacion_Crear", parameters, commandType: CommandType.StoredProcedure);
            modelo.iCveModulo = result != null ? Convert.ToInt32(result.iCveModulo) : 0;
            return modelo;
        }

        public async Task<bool> Editar(REDABI_ModulosInnovacionDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveModulo", modelo.iCveModulo);
            parameters.Add("@iCveComunidad", modelo.iCveComunidad);
            parameters.Add("@cNombreModulo", modelo.cNombreModulo);
            parameters.Add("@iCveEntidadFederativa", modelo.iCveEntidadFederativa);
            parameters.Add("@iCveMunicipio", modelo.iCveMunicipio);
            parameters.Add("@cLocalidad", modelo.cLocalidad);
            parameters.Add("@dLatitud", modelo.dLatitud);
            parameters.Add("@dLongitud", modelo.dLongitud);
            parameters.Add("@dSuperficie", modelo.dSuperficie);
            parameters.Add("@iCveTipoSuelo", modelo.iCveTipoSuelo);
            parameters.Add("@iCveRegimenHidrico", modelo.iCveRegimenHidrico);
            parameters.Add("@cVariedadesTrabajadas", modelo.cVariedadesTrabajadas);

            await connection.ExecuteAsync(
                "dbo.REDABI_ModulosInnovacion_Editar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> Eliminar(int id)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveModulo", id);
            await connection.ExecuteAsync(
                "dbo.REDABI_ModulosInnovacion_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }
    }
}
