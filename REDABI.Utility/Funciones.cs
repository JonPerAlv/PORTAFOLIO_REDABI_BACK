using REDABI.Utility.Logging;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace REDABI.Utility
{
    public class Funciones
    {
        public static int DiferenciaDiasHoy(DateTime fechaRevisar)
        {
            DateTime fechahoy = DateTime.Now;
            TimeSpan diferencia = fechahoy.Subtract(fechaRevisar);
            int diferenciaDias = diferencia.Days;

            return diferenciaDias;
        }
    }

    public static class LoggerService
    {
        private static IErrorLogQueue? _queueInstance;

        public static void SetQueue(IErrorLogQueue queue)
        {
            _queueInstance = queue;
        }

        public static void RegistrarError(Exception? ex, string origen = "", string usuario = "", string cPassword = "", string requestPayload = "", string responseData = "")
        {
            if (ex == null && string.IsNullOrEmpty(responseData)) return;

            string mensaje = ex?.Message ?? responseData;
            string stackTrace = ex?.StackTrace ?? "";
            DateTime fecha = DateTime.Now;

            if (_queueInstance != null)
            {
                _queueInstance.Enqueue(new LogErrorItem
                {
                    Timestamp = fecha,
                    Severity = "Error",
                    Origen = origen,
                    Usuario = usuario,
                    RequestPath = requestPayload,
                    Message = mensaje,
                    StackTrace = stackTrace,
                    InnerException = ex?.InnerException?.Message
                });
                return;
            }

            // Fallback no bloqueante en hilo secundario si no hay cola inyectada
            _ = Task.Run(() =>
            {
                try
                {
                    string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "Logs");
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    string fileName = $"error_log_{fecha:yyyy-MM-dd}.log";
                    string path = Path.Combine(folder, fileName);

                    var sb = new StringBuilder();
                    sb.AppendLine("================================================================================");
                    sb.AppendLine($"[FECHA/HORA]      : {fecha:yyyy-MM-dd HH:mm:ss.fff}");
                    sb.AppendLine($"[NIVEL]           : Error");
                    sb.AppendLine($"[ORIGEN]          : {origen}");
                    sb.AppendLine($"[USUARIO]         : {usuario}");
                    sb.AppendLine($"[REQUEST/PAYLOAD] : {requestPayload}");
                    sb.AppendLine($"[MENSAJE]         : {mensaje}");
                    if (!string.IsNullOrWhiteSpace(stackTrace))
                    {
                        sb.AppendLine("[STACKTRACE]      :");
                        sb.AppendLine(stackTrace);
                    }
                    sb.AppendLine("================================================================================\n");

                    File.AppendAllText(path, sb.ToString(), Encoding.UTF8);
                }
                catch
                {
                    // Silencioso fail-safe
                }
            });
        }
    }
}
