# New-dotnet-ERP

Clean-slate enterprise ERP core in C#/.NET.

## Stack

- .NET 10 LTS
- ASP.NET Core
- PostgreSQL
- Entity Framework Core / Npgsql
- xUnit

## Architecture

API -> Application -> Domain
               ^
               |
        Infrastructure -> PostgreSQL

Business rules belong in Domain. Use cases belong in Application. Persistence belongs in Infrastructure. API is the transport boundary.

## Run

    dotnet restore
    dotnet build
    dotnet test
    dotnet run --project src/Erp.Api

Endpoints:

- GET /
- GET /health
- Swagger in Development

## Product principle

Do not rewrite the legacy ERP line-by-line. Rebuild around normalized business domains, explicit invariants, clean extension boundaries, and customer/data migration.
