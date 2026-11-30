using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace REDABI.Utility
{
    /// <summary>
    /// Middleware para inyección de cabeceras de seguridad HTTP (X-Content-Type-Options, X-Frame-Options, HSTS, CSP, etc.)
    /// Punto 6 del Oficio ALIMENTACIÓN/UAF/GS/569/2026
    /// </summary>
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;

                // 1. Evitar MIME-sniffing
                if (!headers.ContainsKey("X-Content-Type-Options"))
                {
                    headers["X-Content-Type-Options"] = "nosniff";
                }

                // 2. Mitigar Clickjacking: SAMEORIGIN
                if (!headers.ContainsKey("X-Frame-Options"))
                {
                    headers["X-Frame-Options"] = "SAMEORIGIN";
                }

                // 3. Protección contra XSS reflejado en navegadores
                if (!headers.ContainsKey("X-XSS-Protection"))
                {
                    headers["X-XSS-Protection"] = "1; mode=block";
                }

                // 4. Política de Referrer estricta para evitar fugas de tokens o rutas internas
                if (!headers.ContainsKey("Referrer-Policy"))
                {
                    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
                }

                // 5. HSTS (HTTP Strict Transport Security): forzar HTTPS estricto
                if (!headers.ContainsKey("Strict-Transport-Security"))
                {
                    headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";
                }

                // 6. Permissions-Policy: restringir APIs del navegador no utilizadas
                if (!headers.ContainsKey("Permissions-Policy"))
                {
                    headers["Permissions-Policy"] = "accelerometer=(), camera=(), geolocation=(), gyroscope=(), magnetometer=(), microphone=(), payment=(), usb=()";
                }

                // 7. Content-Security-Policy (CSP): control de orígenes y frame-ancestors
                if (!headers.ContainsKey("Content-Security-Policy"))
                {
                    headers["Content-Security-Policy"] = "default-src 'self'; frame-ancestors 'self' http://localhost:* https://localhost:*;";
                }

                return Task.CompletedTask;
            });

            await _next(context);
        }
    }

    public static class SecurityHeadersMiddlewareExtensions
    {
        public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SecurityHeadersMiddleware>();
        }
    }
}
