# Architecture

## Overview

Santo Expedito V2 is a layered .NET 10 application. The design keeps business rules independent from UI, database, and file formats.

## Layers

```text
Web (MVC/Razor)
  -> Application (use cases, ports, validation)
    -> Domain (entities, value objects, rules)
Infrastructure (EF Core, PostgreSQL, Excel, audit, auth)
  -> Application/Domain implementations
```

## Dependency rules

- **Domain**: no references to ASP.NET Core, EF Core, Npgsql, ClosedXML/EPPlus, or external SDKs.
- **Application**: references Domain; defines interfaces/ports for persistence, file import/export, clock, auditing, identity.
- **Infrastructure**: references Application and Domain; implements ports; contains EF Core DbContext, migrations, repositories, Excel adapters.
- **Web**: references Application; references Infrastructure only for DI composition/root.

## Core design decisions

- **SOLID**: small interfaces, constructor injection, single-responsibility services/use cases.
- **Typed UI models**: controllers map requests to application commands/queries and return typed ViewModels.
- **Validation**: server-side validation in Application; UI adds formatting/masks for UX.
- **Formatting**: centralized formatters/parsers for CPF, phone, CEP, email, currency, and dates.
- **Persistence**: PostgreSQL with EF Core migrations; explicit FK relationships.
- **Audit trail**: data changes write audit events used by notification center.
- **Excel**: import/export isolated behind ports so library choice does not leak into domain.

## Cross-cutting concerns

| Concern | Approach |
|---|---|
| Authentication | Cookie auth, strong password hashing, role/policy authorization |
| Validation | Fluent/DataAnnotations at edge + domain invariants in Application/Domain |
| Logging | Structured logging; no sensitive data in logs |
| Errors | Result pattern or controlled exceptions at boundaries; user-safe messages |
| Time | Inject clock abstraction for testability |
| Money | `decimal` with explicit scale; no floating point |
| Dates | Store unambiguous date/time types; format as `pt-BR` in UI |

## Planned modules

- Identity/Admin users
- Clients and Pets
- Plans and Scheduling
- Payments/Due dates
- Excel Import/Export
- Notifications/Audit
- Dashboard/Reports
