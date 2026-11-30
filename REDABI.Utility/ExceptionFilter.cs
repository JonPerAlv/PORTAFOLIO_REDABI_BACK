using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using REDABI.Utility.Logging;
using System;

namespace REDABI.Utility
{
    public class ExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            try
            {
                var queue = context.HttpContext.RequestServices?.GetService<IErrorLogQueue>();
                if (queue != null && context.Exception != null)
                {
                    string origen = context.ActionDescriptor?.DisplayName ?? context.HttpContext.Request.Path;
                    string usuario = context.HttpContext.User?.Identity?.Name ?? "Anonimo";
                    string requestPath = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}{context.HttpContext.Request.QueryString}";
                    var ip = context.HttpContext.Connection?.RemoteIpAddress?.ToString();

                    queue.Enqueue(new LogErrorItem
                    {
                        Timestamp = DateTime.Now,
                        Severity = "Error",
                        Origen = origen,
                        Usuario = usuario,
                        RequestPath = requestPath,
                        HttpMethod = context.HttpContext.Request.Method,
                        IpAddress = ip,
                        Message = context.Exception.Message,
                        StackTrace = context.Exception.StackTrace,
                        InnerException = context.Exception.InnerException?.Message
                    });
                }
            }
            catch
            {
                // Fail-safe absoluto
            }

            var response = new Response<bool>
            {
                status = false,
                msg = context.Exception.Message
            };

            context.Result = new OkObjectResult(response);
        }
    }
}

