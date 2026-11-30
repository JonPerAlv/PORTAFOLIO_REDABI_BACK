# REDABI — Enterprise Backend API (.NET 10 + OCR & Cloud Integration)

[![CI](https://github.com/JonPerAlv/PORTAFOLIO_REDABI_BACK/actions/workflows/ci.yml/badge.svg)](https://github.com/JonPerAlv/PORTAFOLIO_REDABI_BACK/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4)
![OCR](https://img.shields.io/badge/OCR-CURP%20%2F%20INE-0A66C2)
![License](https://img.shields.io/badge/Edition-Sanitized%20Portfolio-2ea44f)

Enterprise REST API built with **.NET 10 (ASP.NET Core)** using an N-Tier architecture for a nationwide food-supply traceability and beneficiary management platform — covering producers, communities, agricultural plots, vegetative monitoring, **OCR validation of official IDs (CURP/INE)**, **Google Drive cloud storage**, and **JWT + 2FA security**.

> **Portfolio Note:** This repository is a **sanitized public snapshot** of a production enterprise backend. Commit history is intentionally squashed, and all connection strings, private keys, licenses, and secrets were removed. Configure via environment variables or `REDABI.API/appsettings.Example.json` for local execution.

---

## Architecture Overview

```mermaid
flowchart LR
    Client["Angular 19 SPA<br/>(PORTAFOLIO_REDABI_FRONT)"] -->|HTTPS + JWT + 2FA| API["REDABI.API<br/>Controllers, Security Headers,<br/>Swagger, Audit Trail"]
    API --> BLL["REDABI.BLL<br/>Business Logic & Workflows"]
    API -.-> IOC["REDABI.IOC<br/>Dependency Injection"]
    BLL --> DAL["REDABI.DAL<br/>Repositories (SQL Server)"]
    DAL --> DB[("Microsoft SQL Server")]
    BLL --> OCR["Redabi.Curp<br/>OCR Engine (CURP / INE)"]
    BLL --> Drive["Google Drive API<br/>(Service Account)"]
    API --> Util["REDABI.Utility<br/>JWT, Token Renewal, SMTP 2FA,<br/>XSS Sanitizer, CSP/HSTS"]
```

### Solution Structure (`REDABI.sln`)

```text
REDABI.sln
├── REDABI.API            # REST controllers, security middlewares, Swagger & configuration
├── REDABI.BLL            # Business logic and application services
├── REDABI.DAL            # Data access and repositories (SQL Server)
├── REDABI.DTO            # Data Transfer Objects (request/response contracts)
├── REDABI.Model          # Domain entities
├── REDABI.IOC            # Dependency Injection registrations
├── REDABI.Utility        # JWT, token renewal, SMTP email/2FA, sanitization & security headers
└── Redabi.Curp           # OCR extraction and validation engine for CURP / INE documents
```

---

## Key Technical Highlights

- **Enterprise Security & Auditing:** JWT authentication with automatic sliding token renewal middleware, email-based 2FA, input sanitization filter, HTTP security headers (CSP/HSTS), and full operation audit logging.
- **Document Processing & OCR (`Redabi.Curp`):** Automated reading and validation of official identity documents (CURP and INE) with configurable confidence thresholds.
- **Cloud Storage Integration:** Structured upload and folder organization of digital dossiers in Google Drive via Service Account credentials injected through environment variables.
- **Reporting & Exports:** Automated generation of certificates, annexes, and tabular executive reports.

---

## Related Repositories

- **Frontend (Angular 19 + RBAC/2FA):** [PORTAFOLIO_REDABI_FRONT](https://github.com/JonPerAlv/PORTAFOLIO_REDABI_FRONT)
- **GitHub Profile & Full Portfolio:** [JonPerAlv](https://github.com/JonPerAlv)

---

## Local Setup

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Microsoft SQL Server (local or remote)

### Steps
1. Configure `REDABI.API/appsettings.json` using `REDABI.API/appsettings.Example.json` (or User Secrets / environment variables):
   - `ConnectionStrings:cadenaSQL` — SQL Server connection string
   - `Jwt:Key` & `settings:secretKey` — Secret key (minimum 32 characters)
   - `Smtp:*` — SMTP settings for 2FA and notifications
   - `GOOGLE_APPLICATION_CREDENTIALS_JSON` — Optional Service Account JSON for Google Drive uploads
   - `SYNCFUSION_LICENSE_KEY` — Optional license key for Syncfusion document generation
2. Restore and run:
   ```bash
   dotnet restore REDABI.sln
   dotnet run --project REDABI.API/REDABI.API.csproj
   ```

---

## Author

**Jonathan Peralta** — Senior Full-Stack .NET & Angular Engineer | Technical Project Lead  
[LinkedIn](https://www.linkedin.com/in/jonperalv) · [GitHub](https://github.com/JonPerAlv)
