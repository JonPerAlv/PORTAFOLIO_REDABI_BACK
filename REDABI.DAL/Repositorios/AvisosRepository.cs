using Dapper;
using Microsoft.Data.SqlClient;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios
{
    public class AvisosRepository : IAvisosRepository
    {
        public async Task<List<REDABI_AvisoDTO>> Listar(bool soloActivos = true, int iCveUsuario = 0)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@bSoloActivos", soloActivos);
            parameters.Add("@iCveUsuario", iCveUsuario);
            var result = await connection.QueryAsync<REDABI_AvisoDTO>(
                "dbo.REDABI_Avisos_Listar", parameters, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        public async Task<REDABI_AvisoDTO?> Obtener(int id)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveAviso", id);
            return await connection.QueryFirstOrDefaultAsync<REDABI_AvisoDTO>(
                "dbo.REDABI_Avisos_Obtener", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<REDABI_AvisoDTO> Upsert(REDABI_AvisoDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveAviso", modelo.iCveAviso);
            parameters.Add("@cTitulo", modelo.cTitulo);
            parameters.Add("@cContenido", modelo.cContenido);
            parameters.Add("@cTipo", modelo.cTipo ?? "INFORMATIVO");
            parameters.Add("@dFechaInicio", modelo.dFechaInicio);
            parameters.Add("@dFechaFin", modelo.dFechaFin);
            parameters.Add("@dFechaVigencia", modelo.dFechaVigencia);
            parameters.Add("@bActivo", modelo.bActivo);
            parameters.Add("@bRequiereConfirmacion", modelo.bRequiereConfirmacion);
            int idUsuario = (modelo.iCveUsuario.HasValue && modelo.iCveUsuario.Value > 0)
                ? modelo.iCveUsuario.Value
                : (modelo.iCveAviso == 0 ? modelo.iCveUsuarioRegistro : (modelo.iCveUsuarioUltimaActualizacion ?? 0));
            parameters.Add("@iCveUsuario", idUsuario);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.REDABI_Avisos_Upsert", parameters, commandType: CommandType.StoredProcedure);
            if (result != null)
            {
                modelo.iCveAviso = Convert.ToInt32(result.iCveAviso);
            }
            return modelo;
        }

        public async Task<bool> Eliminar(int id)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveAviso", id);
            await connection.ExecuteAsync(
                "dbo.REDABI_Avisos_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> ConfirmarLectura(int iCveAviso, int iCveUsuario, short? iRespuesta = null)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveAviso", iCveAviso);
            parameters.Add("@iCveUsuario", iCveUsuario);
            parameters.Add("@iRespuesta", iRespuesta);
            await connection.ExecuteAsync(
                "dbo.REDABI_Avisos_ConfirmarLectura", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<REDABI_AvisoConfirmacionDTO>> ConsultarConfirmaciones(int iCveAviso)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveAviso", iCveAviso);
            var result = await connection.QueryAsync<REDABI_AvisoConfirmacionDTO>(
                "dbo.REDABI_Avisos_ConsultarConfirmaciones", parameters, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }
    }
}
