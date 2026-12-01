# Santo Expedito V2

Clean rebuild of the Santo Expedito pet grooming management system.

## Goals

- Rebuild with **.NET 10**, **ASP.NET Core MVC/Razor**, **EF Core**, and **PostgreSQL**.
- Apply **SDD**, **SOLID**, clean code, and strong validation/formatting.
- Support weekly, biweekly, and monthly plans.
- Support Excel import/export for clients and pets.
- Add functional notifications for changed client/data records.
- Dockerize after core application is stable.

## Status

Phase 0 - agent harness, SDD docs, and project foundation.

## Repository layout

- `docs/` - specs, ADRs, architecture, glossary
- `src/` - application source by layer
- `tests/` - automated tests
- `scripts/` - developer scripts
- `docker/` - containerization assets

## Working agreement

- Read [`AGENTS.md`](AGENTS.md) before making changes.
- Every improvement/modification/bug fix must be an atomic commit.
- No feature work without a spec in `docs/specs/`.

## Planned local commands

These commands will be wired as the .NET solution is scaffolded:

```powershell
dotnet restore
dotnet build
dotnet test
dotnet format
```
