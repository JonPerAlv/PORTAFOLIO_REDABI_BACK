using Dapper;
using Microsoft.Data.SqlClient;

namespace REDABI.Utility
{
    public class ConnectionUtils
    {

        private static string _connectionString = string.Empty;

        public static void Initialize(string connectionString)
        {
            if (!string.IsNullOrEmpty(connectionString))
            {
                _connectionString = connectionString;
            }
        }

        public static async Task<SqlConnection> GetOpenConnection()
        {
            var connection = new SqlConnection(GetConnStr());
            await connection.OpenAsync();
            return connection;
        }

        public static DynamicParameters GetDefaultParameters()
        {
            return new DynamicParameters();
        }

        public static string GetConnStr()
        {
            // Intentar leer de variables de entorno de Azure/OS antes de retornar la local
            var envConnectionString = Environment.GetEnvironmentVariable("ConnectionStrings__cadenaSQL") 
                                      ?? Environment.GetEnvironmentVariable("cadenaSQL");
            if (!string.IsNullOrEmpty(envConnectionString))
            {
                return envConnectionString;
            }
            return _connectionString;
        }
    }
}

