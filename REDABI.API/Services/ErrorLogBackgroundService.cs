using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using REDABI.Utility;
using REDABI.Utility.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace REDABI.API.Services
{
    public class ErrorLogBackgroundService : BackgroundService
    {
        private readonly IErrorLogQueue _queue;
        private readonly IHostEnvironment _env;

        public ErrorLogBackgroundService(IErrorLogQueue queue, IHostEnvironment env)
        {
            _queue = queue;
            _env = env;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Delay(1000, stoppingToken);

            var logDirectory = Path.Combine(_env.ContentRootPath, "App_Data", "Logs");

            // Ejecutar concurrentemente:
            // 1) Procesador de cola en memoria hacia disco físico (.log y .jsonl)
            // 2) Tarea programada nocturna que a las 00:01 importa a SQL Server
            await Task.WhenAll(
                ProcessQueueAsync(logDirectory, stoppingToken),
                RunNightlySyncScheduleAsync(logDirectory, stoppingToken)
            );
        }

        /// <summary>
        /// Proceso diurno continuo: recibe errores de la cola en memoria y escribe únicamente a disco local.
        /// 0% de impacto en SQL Server durante la operación regular.
        /// </summary>
        private async Task ProcessQueueAsync(string logDirectory, CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await foreach (var item in _queue.ReadAllAsync(stoppingToken))
                    {
                        await WriteLogItemToDiskAsync(logDirectory, item);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception)
                {
                    try
                    {
                        await Task.Delay(3000, stoppingToken);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Escribe el error en disco en dos formatos:
        /// 1) .log : legible para humanos si se abre por RDP/bloc de notas.
        /// 2) .jsonl : formato JSON estructurado optimizado para importación masiva nocturna.
        /// </summary>
        private static async Task WriteLogItemToDiskAsync(string logDirectory, LogErrorItem item)
        {
            try
            {
                if (!Directory.Exists(logDirectory))
                {
                    Directory.CreateDirectory(logDirectory);
                }

                string dateSuffix = DateTime.Now.ToString("yyyy-MM-dd");

                // 1. Archivo para lectura humana (.log)
                string logFilePath = Path.Combine(logDirectory, $"error_log_{dateSuffix}.log");
                var sb = new StringBuilder();
                sb.AppendLine("================================================================================");
                sb.AppendLine($"[FECHA/HORA]      : {item.Timestamp:yyyy-MM-dd HH:mm:ss.fff}");
                sb.AppendLine($"[NIVEL]           : {item.Severity}");
                sb.AppendLine($"[ORIGEN]          : {item.Origen ?? "Desconocido"}");
                sb.AppendLine($"[ENDPOINT]        : {item.RequestPath ?? "N/A"}");
                sb.AppendLine($"[MÉTODO]          : {item.HttpMethod ?? "N/A"}");
                sb.AppendLine($"[USUARIO]         : {item.Usuario ?? "Anónimo"}");
                sb.AppendLine($"[IP CLIENTE]      : {item.IpAddress ?? "N/A"}");
                sb.AppendLine($"[MENSAJE]         : {item.Message}");
                if (!string.IsNullOrWhiteSpace(item.InnerException))
                {
                    sb.AppendLine($"[INNER EXCEPTION] : {item.InnerException}");
                }
                if (!string.IsNullOrWhiteSpace(item.CustomData))
                {
                    sb.AppendLine($"[DATOS ADIC.]     : {item.CustomData}");
                }
                if (!string.IsNullOrWhiteSpace(item.StackTrace))
                {
                    sb.AppendLine("[STACKTRACE]      :");
                    sb.AppendLine(item.StackTrace);
                }
                sb.AppendLine("================================================================================\n");

                await File.AppendAllTextAsync(logFilePath, sb.ToString(), Encoding.UTF8);

                // 2. Archivo estructurado para importación nocturna masiva (.jsonl)
                string jsonlFilePath = Path.Combine(logDirectory, $"error_log_{dateSuffix}.jsonl");
                string jsonLine = JsonSerializer.Serialize(item) + Environment.NewLine;
                await File.AppendAllTextAsync(jsonlFilePath, jsonLine, Encoding.UTF8);
            }
            catch
            {
                // Silencioso fail-safe
            }
        }

        /// <summary>
        /// Planificador del proceso nocturno automático:
        /// Se programa para ejecutarse cada día a las 00:01 AM.
        /// </summary>
        private async Task RunNightlySyncScheduleAsync(string logDirectory, CancellationToken stoppingToken)
        {
            // Verificación inicial tras inicio: si hay logs previos no sincronizados, importarlos
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            await ImportPendingLogsToDatabaseAsync(logDirectory, stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    TimeSpan delay = GetDelayUntilNextExecution(targetHour: 0, targetMinute: 1);
                    await Task.Delay(delay, stoppingToken);

                    // A las 00:01 AM: importar logs cerrados del día anterior a SQL Server
                    await ImportPendingLogsToDatabaseAsync(logDirectory, stoppingToken);

                    // Purgar archivos de logs con más de 30 días de antigüedad
                    PurgeOldLogs(logDirectory, retentionDays: 30);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception)
                {
                    // En caso de falla, esperar 5 minutos antes del próximo reintento
                    try
                    {
                        await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Importa a SQL Server todos los archivos .jsonl cerrados (del día anterior o días previos)
        /// mediante SqlBulkCopy en una sola operación masiva.
        /// </summary>
        private static async Task ImportPendingLogsToDatabaseAsync(string logDirectory, CancellationToken stoppingToken)
        {
            try
            {
                if (!Directory.Exists(logDirectory)) return;

                string todayFileName = $"error_log_{DateTime.Now:yyyy-MM-dd}.jsonl";
                var files = Directory.GetFiles(logDirectory, "error_log_*.jsonl");

                var pendingFiles = new List<string>();
                foreach (var file in files)
                {
                    string fileName = Path.GetFileName(file);
                    // Omitir el archivo activo de hoy (se sigue escribiendo) y archivos ya sincronizados
                    if (!string.Equals(fileName, todayFileName, StringComparison.OrdinalIgnoreCase)
                        && !fileName.EndsWith(".synced", StringComparison.OrdinalIgnoreCase))
                    {
                        pendingFiles.Add(file);
                    }
                }

                if (pendingFiles.Count == 0) return;

                string connStr = ConnectionUtils.GetConnStr();
                if (string.IsNullOrWhiteSpace(connStr)) return;

                using var conn = new SqlConnection(connStr);
                await conn.OpenAsync(stoppingToken);

                // Garantizar existencia de la tabla en base de datos
                await EnsureTableExistsAsync(conn, stoppingToken);

                foreach (var filePath in pendingFiles)
                {
                    var lines = await File.ReadAllLinesAsync(filePath, Encoding.UTF8, stoppingToken);
                    if (lines.Length == 0)
                    {
                        // Archivo vacío, renombrar
                        File.Move(filePath, filePath + ".synced", overwrite: true);
                        continue;
                    }

                    var items = new List<LogErrorItem>();
                    foreach (var line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        try
                        {
                            var item = JsonSerializer.Deserialize<LogErrorItem>(line);
                            if (item != null) items.Add(item);
                        }
                        catch { }
                    }

                    if (items.Count > 0)
                    {
                        using var dt = BuildDataTable(items);
                        using var bulkCopy = new SqlBulkCopy(conn)
                        {
                            DestinationTableName = "dbo.REDABI_LogErrores",
                            BulkCopyTimeout = 120
                        };

                        bulkCopy.ColumnMappings.Add("dFechaCaptura", "dFechaCaptura");
                        bulkCopy.ColumnMappings.Add("dFechaImportacion", "dFechaImportacion");
                        bulkCopy.ColumnMappings.Add("cSeveridad", "cSeveridad");
                        bulkCopy.ColumnMappings.Add("cOrigen", "cOrigen");
                        bulkCopy.ColumnMappings.Add("cEndpoint", "cEndpoint");
                        bulkCopy.ColumnMappings.Add("cMetodo", "cMetodo");
                        bulkCopy.ColumnMappings.Add("cUsuario", "cUsuario");
                        bulkCopy.ColumnMappings.Add("cIpCliente", "cIpCliente");
                        bulkCopy.ColumnMappings.Add("cMensaje", "cMensaje");
                        bulkCopy.ColumnMappings.Add("cInnerException", "cInnerException");
                        bulkCopy.ColumnMappings.Add("cCustomData", "cCustomData");
                        bulkCopy.ColumnMappings.Add("cStackTrace", "cStackTrace");

                        await bulkCopy.WriteToServerAsync(dt, stoppingToken);
                    }

                    // Marcar archivo como sincronizado exitosamente
                    File.Move(filePath, filePath + ".synced", overwrite: true);
                }
            }
            catch
            {
                // Fail-safe: si la BD falla o no responde, el archivo queda intacto para reintentar la siguiente noche
            }
        }

        private static async Task EnsureTableExistsAsync(SqlConnection conn, CancellationToken stoppingToken)
        {
            string ddl = @"
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'REDABI_LogErrores')
BEGIN
    CREATE TABLE dbo.REDABI_LogErrores (
        iCveError BIGINT IDENTITY(1,1) PRIMARY KEY,
        dFechaCaptura DATETIME NOT NULL,
        dFechaImportacion DATETIME NOT NULL DEFAULT GETDATE(),
        cSeveridad VARCHAR(20) NULL,
        cOrigen NVARCHAR(250) NULL,
        cEndpoint NVARCHAR(500) NULL,
        cMetodo VARCHAR(10) NULL,
        cUsuario NVARCHAR(100) NULL,
        cIpCliente VARCHAR(50) NULL,
        cMensaje NVARCHAR(MAX) NULL,
        cInnerException NVARCHAR(MAX) NULL,
        cCustomData NVARCHAR(MAX) NULL,
        cStackTrace NVARCHAR(MAX) NULL
    );

    CREATE NONCLUSTERED INDEX IX_REDABI_LogErrores_dFechaCaptura ON dbo.REDABI_LogErrores(dFechaCaptura DESC);
END";
            using var cmd = new SqlCommand(ddl, conn);
            await cmd.ExecuteNonQueryAsync(stoppingToken);
        }

        private static DataTable BuildDataTable(List<LogErrorItem> items)
        {
            var dt = new DataTable();
            dt.Columns.Add("dFechaCaptura", typeof(DateTime));
            dt.Columns.Add("dFechaImportacion", typeof(DateTime));
            dt.Columns.Add("cSeveridad", typeof(string));
            dt.Columns.Add("cOrigen", typeof(string));
            dt.Columns.Add("cEndpoint", typeof(string));
            dt.Columns.Add("cMetodo", typeof(string));
            dt.Columns.Add("cUsuario", typeof(string));
            dt.Columns.Add("cIpCliente", typeof(string));
            dt.Columns.Add("cMensaje", typeof(string));
            dt.Columns.Add("cInnerException", typeof(string));
            dt.Columns.Add("cCustomData", typeof(string));
            dt.Columns.Add("cStackTrace", typeof(string));

            DateTime now = DateTime.Now;
            foreach (var item in items)
            {
                dt.Rows.Add(
                    item.Timestamp,
                    now,
                    item.Severity ?? "Error",
                    item.Origen ?? (object)DBNull.Value,
                    item.RequestPath ?? (object)DBNull.Value,
                    item.HttpMethod ?? (object)DBNull.Value,
                    item.Usuario ?? (object)DBNull.Value,
                    item.IpAddress ?? (object)DBNull.Value,
                    item.Message ?? (object)DBNull.Value,
                    item.InnerException ?? (object)DBNull.Value,
                    item.CustomData ?? (object)DBNull.Value,
                    item.StackTrace ?? (object)DBNull.Value
                );
            }

            return dt;
        }

        private static TimeSpan GetDelayUntilNextExecution(int targetHour = 0, int targetMinute = 1)
        {
            DateTime now = DateTime.Now;
            DateTime nextRun = now.Date.AddHours(targetHour).AddMinutes(targetMinute);
            if (now >= nextRun)
            {
                nextRun = nextRun.AddDays(1);
            }
            return nextRun - now;
        }

        private static void PurgeOldLogs(string logDirectory, int retentionDays)
        {
            try
            {
                if (!Directory.Exists(logDirectory)) return;

                var directoryInfo = new DirectoryInfo(logDirectory);
                var cutoffDate = DateTime.Now.AddDays(-retentionDays);

                // Purgar archivos .log y .jsonl.synced antiguos
                foreach (var file in directoryInfo.GetFiles("error_log_*.*"))
                {
                    if (file.LastWriteTime < cutoffDate)
                    {
                        try
                        {
                            file.Delete();
                        }
                        catch { }
                    }
                }
            }
            catch
            {
                // Fail-safe
            }
        }
    }
}
