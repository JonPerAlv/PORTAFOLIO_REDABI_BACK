using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Dapper;
using System.Data;
using REDABI.DTO;

namespace REDABI.Utility
{
    /// <summary>
    /// Middleware para renovación automática de tokens JWT
    /// </summary>
    public class TokenRenewalMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;
        private readonly int _renewalThresholdMinutes;

        public TokenRenewalMiddleware(
            RequestDelegate next,
            IConfiguration configuration)
        {
            _next = next;
            _config = configuration;
            // Renovar si expira en menos de 15 minutos
            _renewalThresholdMinutes = configuration.GetValue<int>("settings:tokenRenewalThresholdMinutes", 15);
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Extraer token del header Authorization
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (!string.IsNullOrEmpty(token))
            {
                try
                {
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var jwtKey = _config["Jwt:Key"];
                    var jwtIssuer = _config["Jwt:Issuer"];
                    var jwtAudience = _config["Jwt:Audience"];

                    if (string.IsNullOrEmpty(jwtKey))
                    {
                        await _next(context);
                        return;
                    }

                    var key = Encoding.UTF8.GetBytes(jwtKey);

                    // Validar token actual
                    tokenHandler.ValidateToken(token, new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ValidateIssuer = true,
                        ValidIssuer = jwtIssuer,
                        ValidateAudience = true,
                        ValidAudience = jwtAudience ?? jwtIssuer,
                        ClockSkew = TimeSpan.Zero
                    }, out SecurityToken validatedToken);

                    var jwtToken = (JwtSecurityToken)validatedToken;
                    var expirationTime = jwtToken.ValidTo;
                    var now = DateTime.UtcNow;
                    var timeUntilExpiration = expirationTime - now;

                    // Si el token está por expirar (menos de X minutos), renovarlo
                    if (timeUntilExpiration.TotalMinutes < _renewalThresholdMinutes)
                    {
                        var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                        bool usuarioActivo = true;

                        if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int iCveUsuario))
                        {
                            try
                            {
                                using var conn = await ConnectionUtils.GetOpenConnection();
                                var parameters = new DynamicParameters();
                                parameters.Add("@iCveUsuario", iCveUsuario);
                                var usuarioDetalle = await conn.QueryFirstOrDefaultAsync<MIG_UsuariosListaDTO>(
                                    "dbo.MIG_Usuarios_GetDetail",
                                    parameters,
                                    commandType: CommandType.StoredProcedure);

                                if (usuarioDetalle == null || usuarioDetalle.iCveEstatus != 1)
                                {
                                    usuarioActivo = false;
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"⚠️ Error verificando vigencia de usuario en renovación: {ex.Message}");
                            }
                        }

                        if (usuarioActivo)
                        {
                            var newToken = GenerateNewToken(jwtToken.Claims);
                        
                        // Agregar headers ANTES de que se escriba el body
                        context.Response.OnStarting(() =>
                        {
                                context.Response.Headers["X-New-Token"] = newToken;
                                context.Response.Headers["X-Token-Renewed"] = "true";
                            Console.WriteLine($"🔄 Token renovado automáticamente. Expiraba en {timeUntilExpiration.TotalMinutes:F1} minutos");
                            return Task.CompletedTask;
                            });
                        }
                        else
                        {
                            context.Response.OnStarting(() =>
                            {
                                context.Response.Headers["X-Token-Revoked"] = "true";
                                Console.WriteLine($"🚫 Renovación rechazada: usuario inactivo o revocado ({userIdClaim})");
                                return Task.CompletedTask;
                            });
                        }
                    }
                }
                catch (SecurityTokenExpiredException)
                {
                    // Token expirado - el frontend debe manejar esto
                    context.Response.OnStarting(() =>
                    {
                        context.Response.Headers.Add("X-Token-Expired", "true");
                        Console.WriteLine("⚠️ Token expirado detectado");
                        return Task.CompletedTask;
                    });
                }
                catch (Exception ex)
                {
                    // Token inválido - ignorar y continuar (el middleware de autenticación lo manejará)
                    Console.WriteLine($"⚠️ Error validando token en middleware de renovación: {ex.Message}");
                }
            }

            await _next(context);
        }

        private string GenerateNewToken(IEnumerable<Claim> claims)
        {
            var jwtKey = _config["Jwt:Key"];
            var jwtIssuer = _config["Jwt:Issuer"];
            var jwtAudience = _config["Jwt:Audience"];
            var jwtExpireMinutes = _config["Jwt:ExpireMinutes"];

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(jwtKey ?? throw new InvalidOperationException("JWT Key no configurada"));

            // Actualizar el claim jti (JWT ID) para que sea único
            var claimsList = claims.ToList();
            var jtiClaim = claimsList.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti);
            if (jtiClaim != null)
            {
                claimsList.Remove(jtiClaim);
            }
            claimsList.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claimsList),
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtExpireMinutes ?? "120")),
                Issuer = jwtIssuer,
                Audience = jwtAudience ?? jwtIssuer,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    /// <summary>
    /// Extension method para agregar el middleware a la aplicación
    /// </summary>
    public static class TokenRenewalMiddlewareExtensions
    {
        public static IApplicationBuilder UseTokenRenewal(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<TokenRenewalMiddleware>();
        }
    }
}

