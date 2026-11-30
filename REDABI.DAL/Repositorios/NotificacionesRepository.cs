using Dapper;
using Microsoft.Data.SqlClient;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios
{
    public class NotificacionesRepository : INotificacionesRepository
    {
        public async Task<int> Contar(int idUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            var result = await connection.ExecuteScalarAsync<int>(
                "dbo.REDABI_Notificacion_Contar",
                parameters,
                commandType: CommandType.StoredProcedure);
            return result;
        }

        public async Task<NotificacionListarRespuestaDTO> Listar(int idUsuario, int pagina = 1, int tamano = 20)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iPagina", pagina);
            parameters.Add("@iTamano", tamano);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.REDABI_Notificacion_Listar",
                parameters,
                commandType: CommandType.StoredProcedure);

            var items = (await multi.ReadAsync<NotificacionDTO>()).ToList();
            var total = await multi.ReadFirstOrDefaultAsync<int>();

            var respuesta = new NotificacionListarRespuestaDTO
            {
                items = items,
                bHayMas = (pagina * tamano) < total
            };

            return respuesta;
        }

        public async Task<bool> MarcarVistas(int idUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            await connection.ExecuteAsync(
                "dbo.REDABI_Notificacion_MarcarVistas",
                parameters,
                commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> Responder(int idNotificacion, int idUsuario, short respuesta)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveNotificacion", idNotificacion);
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iRespuesta", respuesta);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.REDABI_Notificacion_Responder",
                parameters,
                commandType: CommandType.StoredProcedure);

            if (result != null && (int?)result.status == 0)
            {
                throw new System.InvalidOperationException((string?)result.msg ?? "No fue posible responder la notificación.");
            }

            return true;
        }
    }
}
