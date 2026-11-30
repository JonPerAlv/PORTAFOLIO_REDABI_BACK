using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using REDABI.Utility;
using REDABI.Utility.Logging;
using System;
using System.Threading.Tasks;

namespace REDABI.API.Middleware
{
    public class ErrorLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                // Encolar error de manera asíncrona y no bloqueante
                try
                {
                    var queue = context.RequestServices.GetService<IErrorLogQueue>();
                    if (queue != null)
                    {
                        var user = context.User?.Identity?.Name ?? "Anonimo";
                        var path = context.Request?.Path.Value ?? "";
                        var method = context.Request?.Method ?? "";
                        var query = context.Request?.QueryString.Value ?? "";
                        var ip = context.Connection?.RemoteIpAddress?.ToString();

                        queue.Enqueue(new LogErrorItem
                        {
                            Timestamp = DateTime.Now,
                            Severity = "Fatal",
                            Origen = "Middleware Excepción Global No Controlada",
                            Usuario = user,
                            RequestPath = $"{method} {path}{query}",
                            HttpMethod = method,
                            IpAddress = ip,
                            Message = ex.Message,
                            StackTrace = ex.StackTrace,
                            InnerException = ex.InnerException?.Message
                        });
                    }
                }
                catch
                {
                    // Fail-safe absoluto
                }

                // Si la respuesta aún no inició, retornar un JSON estándar consistente con REDABI
                if (!context.Response.HasStarted)
                {
                    context.Response.ContentType = "application/json";
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                    var response = new Response<object>
                    {
                        status = false,
                        msg = "Ocurrió un error inesperado al procesar la solicitud en el servidor.",
                        value = null
                    };

                    await context.Response.WriteAsJsonAsync(response);
                }
            }
        }
    }
}
