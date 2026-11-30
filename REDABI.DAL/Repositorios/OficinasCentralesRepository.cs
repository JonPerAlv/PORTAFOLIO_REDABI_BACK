using Dapper;
using Microsoft.Data.SqlClient;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios
{
    public class OficinasCentralesRepository : IOficinasCentralesRepository
    {
        public async Task<List<REDABI_OCResumenDTO>> ObtenerResumen(int? idEntidad)
        {
            return await ListarPorEntidad<REDABI_OCResumenDTO>("dbo.REDABI_OC_Resumen", idEntidad);
        }

        public async Task<List<REDABI_OCTendenciaDTO>> ObtenerTendencia(int? idEntidad, int iDias)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveEntidadFederativa", idEntidad);
            parameters.Add("@iDias", iDias);
            var result = await connection.QueryAsync<REDABI_OCTendenciaDTO>(
                "dbo.REDABI_OC_Tendencia", parameters, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        public async Task<List<REDABI_OCEmbudoDTO>> ObtenerEmbudo(int? idEntidad)
        {
            return await ListarPorEntidad<REDABI_OCEmbudoDTO>("dbo.REDABI_OC_Embudo", idEntidad);
        }

        public async Task<REDABI_OCTecnicosDTO> ObtenerTecnicos(int? idEntidad, int iPagina, int iTamPagina, string? cBusqueda, int? iGrupoAvance, int? iNivelActividad, string? cOrden)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveEntidadFederativa", idEntidad);
            parameters.Add("@iPagina", iPagina);
            parameters.Add("@iTamPagina", iTamPagina);
            parameters.Add("@cBusqueda", cBusqueda);
            parameters.Add("@iGrupoAvance", iGrupoAvance);
            parameters.Add("@iNivelActividad", iNivelActividad);
            parameters.Add("@cOrden", cOrden ?? "avance");
            var filas = (await connection.QueryAsync<REDABI_OCTecnicoDTO>(
                "dbo.REDABI_OC_Tecnicos", parameters, commandType: CommandType.StoredProcedure)).AsList();

            return new REDABI_OCTecnicosDTO { Filas = filas, iTotal = filas.Count > 0 ? filas[0].iTotal : 0 };
        }

        public async Task<List<REDABI_OCTecnicosDistribucionDTO>> ObtenerTecnicosDistribucion(int? idEntidad)
        {
            return await ListarPorEntidad<REDABI_OCTecnicosDistribucionDTO>("dbo.REDABI_OC_Tecnicos_Distribucion", idEntidad);
        }

        public async Task<List<REDABI_OCRevisionEtapaDTO>> ObtenerRevisionesEtapas(int? idEntidad)
        {
            return await ListarPorEntidad<REDABI_OCRevisionEtapaDTO>("dbo.REDABI_OC_Revisiones_Etapas", idEntidad);
        }

        public async Task<List<REDABI_OCEnCorreccionDTO>> ObtenerEnCorreccion(int? idEntidad)
        {
            return await ListarPorEntidad<REDABI_OCEnCorreccionDTO>("dbo.REDABI_OC_EnCorreccion", idEntidad);
        }

        public async Task<List<REDABI_OCConfigDTO>> ObtenerConfig()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var result = await connection.QueryAsync<REDABI_OCConfigDTO>(
                "dbo.REDABI_OC_Config_Lista", commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        /// <summary>
        /// Recalcula el corte de hoy del alcance. El nacional tarda ~90 s, por eso el timeout de 180 (Dapper
        /// usa 30). El tope de 20 min y el candado los aplica el SP y llegan como bEjecutado = 0, no como error.
        /// </summary>
        public async Task<REDABI_OCActualizarDTO> Actualizar(int? idEntidad, int idUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveEntidadFederativa", idEntidad);
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@bManual", false);
            return await connection.QuerySingleAsync<REDABI_OCActualizarDTO>(
                "dbo.REDABI_OC_Corte_Calcular", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 180);
        }

        private static async Task<List<T>> ListarPorEntidad<T>(string cProcedimiento, int? idEntidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveEntidadFederativa", idEntidad);
            var result = await connection.QueryAsync<T>(
                cProcedimiento, parameters, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }
    }
}
