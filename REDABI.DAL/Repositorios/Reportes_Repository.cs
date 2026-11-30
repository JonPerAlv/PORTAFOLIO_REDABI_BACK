using Dapper;
using Microsoft.Data.SqlClient;
using REDABI.DAL.DBContext;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using System.Data;

namespace REDABI.DAL.Repositorios
{
    public class Reportes_Repository : IReportes_Repository
    {
        public async Task<List<REDABI_CatReporteDTO>> GetReportesAsync()
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    var result = await connection.QueryAsync<REDABI_CatReporteDTO>("dbo.REDABI_Leer_Lista_CatReporte", commandType: CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<REDABI_CatReporteCompartidoDTO>> GetReportesCompartidosAsync()
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    var result = await connection.QueryAsync<REDABI_CatReporteCompartidoDTO>("dbo.REDABI_Leer_Lista_CatReportesCompartidos", commandType: CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<dynamic>> ExecuteReportAsync(string spName, int? iCveEntidadFederativa = null)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    
                    var parameters = new DynamicParameters();
                    if (iCveEntidadFederativa.HasValue)
                    {
                        string checkParamQuery = @"
                            SELECT 1 
                            FROM sys.parameters p
                            INNER JOIN sys.procedures pr ON p.object_id = pr.object_id
                            WHERE pr.name = @spName AND p.name = '@iCveEntidadFederativa';";

                        string pureSpName = spName.Contains(".") ? spName.Substring(spName.LastIndexOf('.') + 1) : spName;
                        pureSpName = pureSpName.Replace("[", "").Replace("]", "");

                        var hasParam = await connection.ExecuteScalarAsync<int?>(checkParamQuery, new { spName = pureSpName });
                        if (hasParam == 1)
                        {
                            parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa.Value);
                        }
                    }

                    // Ejecutar el SP de forma dinámica y obtener los resultados (Timeout: 5 minutos)
                    var result = await connection.QueryAsync<dynamic>(spName, parameters, commandType: CommandType.StoredProcedure, commandTimeout: 300);
                    return result.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<byte[]> ExportarReporteCsvBytesAsync(string spName, int? iCveEntidadFederativa = null, int? iCveTecnico = null, int? iCveMunicipio = null,string? cCveComunidad = null, int? filtroExpedienteCompleto = null, bool enmascararDatosSensibles = false)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = spName;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 300;

                        if (iCveEntidadFederativa.HasValue)
                        {
                            string checkParamQuery = @"
                                SELECT 1 
                                FROM sys.parameters p
                                INNER JOIN sys.procedures pr ON p.object_id = pr.object_id
                                WHERE pr.name = @spName AND p.name = '@iCveEntidadFederativa';";

                            string pureSpName = spName.Contains(".") ? spName.Substring(spName.LastIndexOf('.') + 1) : spName;
                            pureSpName = pureSpName.Replace("[", "").Replace("]", "");

                            using (var checkCmd = connection.CreateCommand())
                            {
                                checkCmd.CommandText = checkParamQuery;
                                checkCmd.Parameters.AddWithValue("@spName", pureSpName);
                                var hasParam = await checkCmd.ExecuteScalarAsync();
                                if (hasParam != null && DBNull.Value != hasParam)
                                {
                                    command.Parameters.AddWithValue("@iCveEntidadFederativa", iCveEntidadFederativa.Value);                                    
                                }
                                
                            }
                        }

                        if (iCveMunicipio.HasValue)
                        {
                            string checkParamQuery = @"
                                SELECT 1 
                                FROM sys.parameters p
                                INNER JOIN sys.procedures pr ON p.object_id = pr.object_id
                                WHERE pr.name = @spName AND p.name = '@iCveMunicipio';";

                            string pureSpName = spName.Contains(".") ? spName.Substring(spName.LastIndexOf('.') + 1) : spName;
                            pureSpName = pureSpName.Replace("[", "").Replace("]", "");

                            using (var checkCmd = connection.CreateCommand())
                            {
                                checkCmd.CommandText = checkParamQuery;
                                checkCmd.Parameters.AddWithValue("@spName", pureSpName);
                                var hasParam = await checkCmd.ExecuteScalarAsync();
                                if (hasParam != null && DBNull.Value != hasParam)
                                {
                                    command.Parameters.AddWithValue("@iCveMunicipio", iCveMunicipio.Value);
                                }                                
                            }
                        }



                        if (iCveTecnico.HasValue)
                        {
                            string checkParamQuery = @"
                                SELECT 1 
                                FROM sys.parameters p
                                INNER JOIN sys.procedures pr ON p.object_id = pr.object_id
                                WHERE pr.name = @spName AND p.name = '@iCveTecnico';";

                            string pureSpName = spName.Contains(".") ? spName.Substring(spName.LastIndexOf('.') + 1) : spName;
                            pureSpName = pureSpName.Replace("[", "").Replace("]", "");

                            using (var checkCmd = connection.CreateCommand())
                            {
                                checkCmd.CommandText = checkParamQuery;
                                checkCmd.Parameters.AddWithValue("@spName", pureSpName);
                                var hasParam = await checkCmd.ExecuteScalarAsync();
                                if (hasParam != null && DBNull.Value != hasParam)
                                {
                                    command.Parameters.AddWithValue("@iCveTecnico", iCveTecnico.Value);
                                }
                            }
                        }

                        if (!string.IsNullOrEmpty(cCveComunidad))
                        {
                            string checkParamQuery = @"
                                SELECT 1 
                                FROM sys.parameters p
                                INNER JOIN sys.procedures pr ON p.object_id = pr.object_id
                                WHERE pr.name = @spName AND p.name = '@cCveComunidad';";
                            string pureSpName = spName.Contains(".") ? spName.Substring(spName.LastIndexOf('.') + 1) : spName;
                            pureSpName = pureSpName.Replace("[", "").Replace("]", "");
                            using (var checkCmd = connection.CreateCommand())
                            {
                                checkCmd.CommandText = checkParamQuery;
                                checkCmd.Parameters.AddWithValue("@spName", pureSpName);
                                var hasParam = await checkCmd.ExecuteScalarAsync();
                                if (hasParam != null && DBNull.Value != hasParam)
                                {
                                    command.Parameters.AddWithValue("@cCveComunidad", cCveComunidad);
                                }
                            }
                        }

                        if(filtroExpedienteCompleto.HasValue)
                        {
                            string checkParamQuery = @"
                                SELECT 1 
                                FROM sys.parameters p
                                INNER JOIN sys.procedures pr ON p.object_id = pr.object_id
                                WHERE pr.name = @spName AND p.name = '@iExpCompleto';";
                            string pureSpName = spName.Contains(".") ? spName.Substring(spName.LastIndexOf('.') + 1) : spName;
                            pureSpName = pureSpName.Replace("[", "").Replace("]", "");
                            using (var checkCmd = connection.CreateCommand())
                            {
                                checkCmd.CommandText = checkParamQuery;
                                checkCmd.Parameters.AddWithValue("@spName", pureSpName);
                                var hasParam = await checkCmd.ExecuteScalarAsync();
                                if (hasParam != null && DBNull.Value != hasParam)
                                {
                                    command.Parameters.AddWithValue("@iExpCompleto", filtroExpedienteCompleto.Value);
                                }
                            }
                        }

                        using (var reader = await command.ExecuteReaderAsync(CommandBehavior.Default))
                        {
                            using (var ms = new MemoryStream())
                            {
                                using (var writer = new StreamWriter(ms, new System.Text.UTF8Encoding(true), bufferSize: 65536, leaveOpen: true))
                                {
                                    int fieldCount = reader.FieldCount;

                                    // 1. Encabezados
                                    for (int i = 0; i < fieldCount; i++)
                                    {
                                        string headerName = reader.GetName(i);
                                        writer.Write($"\"{headerName.Replace("\"", "\"\"")}\"");
                                        if (i < fieldCount - 1) writer.Write(",");
                                    }
                                    writer.WriteLine();

                                    // 2. Filas de datos
                                    while (await reader.ReadAsync())
                                    {
                                        for (int i = 0; i < fieldCount; i++)
                                        {
                                            if (!await reader.IsDBNullAsync(i))
                                            {
                                                string val = reader.GetValue(i)?.ToString() ?? "";
                                                if (enmascararDatosSensibles && !string.IsNullOrWhiteSpace(val))
                                                {
                                                    string hName = reader.GetName(i).ToUpperInvariant();
                                                    if (hName.Contains("CLABE") || hName.Contains("CUENTA") || hName.Contains("BANCARI"))
                                                    {
                                                        string vTrim = val.Trim();
                                                        val = vTrim.Length <= 4 ? new string('*', vTrim.Length) : (new string('*', vTrim.Length - 4) + vTrim.Substring(vTrim.Length - 4));
                                                    }
                                                }
                                                if (reader.GetFieldType(i) == typeof(string))
                                                {
                                                    val = ProtegerTextoParaExcel(val);
                                                }
                                                writer.Write($"\"{val.Replace("\"", "\"\"")}\"");
                                            }
                                            else
                                            {
                                                writer.Write("\"\"");
                                            }

                                            if (i < fieldCount - 1) writer.Write(",");
                                        }
                                        writer.WriteLine();
                                    }

                                    writer.Flush();
                                }
                                return ms.ToArray();
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private static readonly System.Text.RegularExpressions.Regex NumeroPlano =
            new(@"^-?(0|[1-9]\d*)(\.\d+)?$", System.Text.RegularExpressions.RegexOptions.Compiled);

        /// <summary>
        /// Excel adivina el tipo de cada celda de un CSV aunque vaya entre comillas: una comunidad
        /// "21 de Septiembre" sale como fecha y una clave "07001" pierde el cero. Un tabulador al
        /// inicio lo obliga a dejarlo como texto y no se ve; el apóstrofo que se usaba antes sí se
        /// veía, porque en CSV Excel no lo interpreta. El mismo tabulador neutraliza fórmulas
        /// (=, +, -, @). Un número plano en columna de texto se deja tal cual para que se pueda sumar.
        /// Solo aplica a columnas de texto: números y fechas tipados no pueden traer fórmulas.
        /// </summary>
        private static string ProtegerTextoParaExcel(string val)
        {
            if (val.Length == 0 || NumeroPlano.IsMatch(val)) return val;
            char c = val[0];
            bool riesgo = char.IsDigit(c) || c == '=' || c == '+' || c == '-' || c == '@';
            return riesgo ? "\t" + val : val;
        }
    }
}
