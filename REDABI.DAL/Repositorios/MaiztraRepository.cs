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
    /// <summary>
    /// Lecturas de La Maíztra. Toda la validación (rangos, entidades excluidas, localidad
    /// existente) vive en los SPs, que cortan con un código en el <c>RAISERROR</c>; ese texto
    /// llega intacto al front como <c>msg</c>. Los mismos SPs serán las herramientas del
    /// modelo en la fase con IA, por eso no confían en que este lado filtre nada.
    /// </summary>
    public class MaiztraRepository : IMaiztraRepository
    {
        public async Task<REDABI_MaiztraFichaGiraDTO> FichaGira(int iCveEntidadFederativa, int iCveMunicipio, string? cCveLocalidad, int iRadioKm)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa);
            parameters.Add("@iCveMunicipio", iCveMunicipio);
            parameters.Add("@cCveLocalidad", cCveLocalidad);
            parameters.Add("@iRadioKm", iRadioKm);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.REDABI_Maiztra_FichaGira", parameters, commandType: CommandType.StoredProcedure);
            var ficha = await multi.ReadSingleAsync<REDABI_MaiztraFichaGiraDTO>();
            ficha.lenguas = (await multi.ReadAsync<REDABI_MaiztraLenguaDTO>()).ToList();
            ficha.municipios = (await multi.ReadAsync<REDABI_MaiztraMunicipioDTO>()).ToList();
            // El cuarto result set (puntos del mapa) llega con el SP del 2026-10-19; con el
            // anterior la lista se queda vacía en vez de tronar.
            if (!multi.IsConsumed)
                ficha.puntos = (await multi.ReadAsync<REDABI_MaiztraPuntoDTO>()).ToList();
            return ficha;
        }

        public async Task<REDABI_MaiztraResumenDTO> Resumen(int? iCveEntidadFederativa, int? iCveMunicipio)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa);
            parameters.Add("@iCveMunicipio", iCveMunicipio);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.REDABI_Maiztra_Resumen", parameters, commandType: CommandType.StoredProcedure);
            var resumen = await multi.ReadSingleAsync<REDABI_MaiztraResumenDTO>();
            resumen.desglose = (await multi.ReadAsync<REDABI_MaiztraDesgloseDTO>()).ToList();
            resumen.lenguas = (await multi.ReadAsync<REDABI_MaiztraLenguaDTO>()).ToList();
            return resumen;
        }

        public async Task<List<REDABI_MaiztraTerritorioDTO>> Territorios(int? iCveEntidadFederativa, int? iCveMunicipio)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa);
            parameters.Add("@iCveMunicipio", iCveMunicipio);
            var result = await connection.QueryAsync<REDABI_MaiztraTerritorioDTO>(
                "dbo.REDABI_Maiztra_Territorios", parameters, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        /// <summary>
        /// Valor provisional de <c>dbo.REDABI_ConfiguracionSecreta</c> (la llave del modelo).
        /// Nulo si la clave no existe; si la tabla o el SP aún no existen, truena y el servicio
        /// cae a la variable de entorno.
        /// </summary>
        public async Task<string?> ConfiguracionSecreta(string cClave)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@cClave", cClave);
            return await connection.QueryFirstOrDefaultAsync<string?>(
                "dbo.REDABI_ConfiguracionSecreta_Obtener", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task RegistrarBitacora(REDABI_MaiztraBitacoraDTO bitacora)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@cIdConversacion", bitacora.cIdConversacion);
            parameters.Add("@iCveUsuario", bitacora.iCveUsuario);
            parameters.Add("@iPregunta", bitacora.iPregunta);
            parameters.Add("@cPregunta", bitacora.cPregunta);
            parameters.Add("@cRespuesta", bitacora.cRespuesta);
            parameters.Add("@cResultado", bitacora.cResultado);
            parameters.Add("@bVerificada", bitacora.bVerificada);
            parameters.Add("@bFicha", bitacora.bFicha);
            parameters.Add("@iLlamadas", bitacora.iLlamadas);
            parameters.Add("@iTokensEntrada", bitacora.iTokensEntrada);
            parameters.Add("@iTokensSalida", bitacora.iTokensSalida);
            parameters.Add("@iMilisegundos", bitacora.iMilisegundos);
            parameters.Add("@cModelo", bitacora.cModelo);
            parameters.Add("@cHerramientas", bitacora.cHerramientas);
            await connection.ExecuteAsync(
                "dbo.REDABI_Maiztra_Bitacora_Registrar", parameters, commandType: CommandType.StoredProcedure);
        }
    }
}
