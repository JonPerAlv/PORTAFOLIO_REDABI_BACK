using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using REDABI.IOC;
using REDABI.Utility;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configurar límite de tamaño de carga de archivos (50 MB)
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 52428800; // 50 MB
});
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 52428800; // 50 MB
});

// Register Syncfusion License Key
var syncfusionKey = builder.Configuration["SyncfusionLicenseKey"];
if (!string.IsNullOrEmpty(syncfusionKey))
{
    Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(syncfusionKey);
}

// Add services to the container.
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtKey = builder.Configuration["Jwt:Key"];

builder.Services.InyectarDependencias(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSubdomains", policy =>
    {
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
        if (allowedOrigins == null || allowedOrigins.Length == 0)
        {
            throw new InvalidOperationException("La sección de configuración 'Cors:AllowedOrigins' no está definida o está vacía.");
        }
        policy
            .SetIsOriginAllowed(origin => 
            {
                var uri = new Uri(origin);
                return allowedOrigins.Any(allowed => 
                {
                    if (allowed.Contains("*"))
                    {
                        var pattern = allowed.Replace("*", "");
                        return origin.StartsWith(pattern) || uri.Host.EndsWith(pattern.Replace("https://", "").Replace("http://", "").TrimStart('.'));
                    }
                    return origin == allowed || uri.Host == allowed.Replace("https://", "").Replace("http://", "");
                });
            })
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()
            .WithExposedHeaders("X-New-Token", "X-Token-Renewed", "X-Token-Expired");
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
 .AddJwtBearer(options =>
 {
     options.TokenValidationParameters = new TokenValidationParameters
     {
         ValidateIssuer = true,
         ValidateAudience = true,
         ValidateLifetime = true,
         ValidateIssuerSigningKey = true,
         ValidIssuer = jwtIssuer,
         ValidAudience = jwtIssuer,
         IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey ?? string.Empty))
     };
     options.Events = new JwtBearerEvents
     {
         OnMessageReceived = context =>
         {
             var token = context.Request.Query["token"];
             if (string.IsNullOrEmpty(token))
             {
                 token = context.Request.Query["access_token"];
             }
             if (!string.IsNullOrEmpty(token))
             {
                 context.Token = token;
             }
             return Task.CompletedTask;
         }
     };
 });

builder.Services.AddControllers(options =>
    {
        options.Filters.Add<SanitizeInputFilter>();
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var problemDetails = new Microsoft.AspNetCore.Mvc.ValidationProblemDetails(context.ModelState);
            return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(new {
                status = false,
                msg = "Validation failed: " + string.Join(" | ", problemDetails.Errors.SelectMany(e => e.Value)),
                value = problemDetails.Errors
            });
        };
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MIG API", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MIG API v1");
    });
}

app.UseSecurityHeaders();
app.UseCors("AllowSubdomains");

app.UseHttpsRedirection();
app.UseTokenRenewal();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
