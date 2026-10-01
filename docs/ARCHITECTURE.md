# New-dotnet-ERP Architecture

## Direction

Clean-slate ERP core implemented in C#/.NET. Legacy WinForms is a migration source, not an implementation dependency.

## Runtime

- ASP.NET Core Web API
- .NET 10 LTS
- PostgreSQL
- Entity Framework Core/Npgsql at infrastructure boundaries
- Domain model owns business invariants
- Application layer owns use cases
- Infrastructure owns persistence and external adapters
- API owns transport concerns

## Non-goals

- No WinForms port.
- No 1:1 recreation of legacy tables.
- No legacy business rule copy without an explicit current requirement.
- No Cloudflare Worker dependency in the ERP core.
- No premature microservice split.

## Core boundaries

Organization, Party, Master Data, Document/Transaction Lifecycle, Accounting, Inventory, Sales, Purchasing, Manufacturing, Workflow/Approval, Reporting, Extension/App Model.

## Accounting authority

Financial posting is an explicit domain transaction. Journal entries must be balanced before posting. Ledger design will be append-oriented, auditable and reversible.

## Forge-derived concepts

Forge is architectural evidence, not a runtime dependency. Reused concepts are selected rather than mechanically ported:

- canonical document/aggregate writes
- authoritative ledger families
- server-side permission authority
- modular domain packages
- migration/reconciliation as first-class capabilities
- extension boundaries
