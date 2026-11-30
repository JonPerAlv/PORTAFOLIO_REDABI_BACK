# REDABI — Backend API (Portfolio Edition)

API REST empresarial construida en **.NET 10 (ASP.NET Core)** con arquitectura en capas (**N-Tier**) para la gestión de productores, comunidades, parcelas, seguimiento vegetativo, validación documental con OCR (CURP/INE), integración con Google Drive y seguridad basada en JWT + 2FA.

> **Nota de portafolio:** Esta es una versión sanitizada para demostración técnica. Todas las cadenas de conexión, llaves privadas, licencias y secretos fueron removidos; utilice variables de entorno o `appsettings.Example.json` para su ejecución local.

## Arquitectura de la Solución

```text
REDABI.sln
├── REDABI.API            # Controladores REST, middlewares de seguridad, Swagger y configuración
├── REDABI.BLL            # Lógica de negocio y servicios de aplicación
├── REDABI.DAL            # Acceso a datos y repositorios (SQL Server)
├── REDABI.DTO            # Objetos de transferencia de datos (contratos de entrada/salida)
├── REDABI.Model          # Entidades de dominio
├── REDABI.IOC            # Inyección de dependencias
├── REDABI.Utility        # JWT, renovación de tokens, email SMTP, sanitización y cabeceras HTTP
├── Redabi.Curp           # Motor de lectura y validación OCR de CURP/INE
├── REDABI.Conversiones   # Conversión y generación de documentos
└── REDABI.Tests          # Pruebas automatizadas
```

## Características Destacadas

- **Seguridad y Auditoría:** Autenticación JWT con middleware de renovación automática, 2FA por correo electrónico, filtro de sanitización de entradas, cabeceras de seguridad (CSP/HSTS) y bitácora de operaciones.
- **Procesamiento Documental y OCR:** Extracción y validación automática de documentos oficiales (CURP e INE) con umbrales de confianza configurables.
- **Integración Cloud:** Carga y organización estructurada de expedientes en Google Drive mediante Service Account (inyectada por variable de entorno).
- **Reportes y Exportación:** Generación de constancias, anexos y reportes tabulares.

## Configuración Local

1. Configurar `REDABI.API/appsettings.json` tomando como base `REDABI.API/appsettings.Example.json` (o usar User Secrets / variables de entorno):
   - `ConnectionStrings:cadenaSQL` — Cadena de conexión a SQL Server.
   - `Jwt:Key` y `settings:secretKey` — Clave secreta de al menos 32 caracteres.
   - `Smtp:*` — Configuración del servidor de correo para 2FA y notificaciones.
   - `GOOGLE_APPLICATION_CREDENTIALS_JSON` — Variable de entorno con el JSON de la cuenta de servicio (solo si se usa carga a Google Drive).
   - `SYNCFUSION_LICENSE_KEY` — Variable de entorno opcional para generación de documentos con Syncfusion.
2. Restaurar y ejecutar:
   ```bash
   dotnet restore
   dotnet run --project REDABI.API/REDABI.API.csproj
   ```

## Repositorio Relacionado

- **Frontend (Angular 19):** [PORTAFOLIO_REDABI_FRONT](https://github.com/JonPerAlv/PORTAFOLIO_REDABI_FRONT)