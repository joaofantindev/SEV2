# AGENTS.md - Santo Expedito V2 Harness

This repository is the clean rebuild of Santo Expedito. It uses **Spec-Driven Development (SDD)**, **SOLID**, and small auditable changes.

## Non-negotiables

- **Stack**: .NET 10, ASP.NET Core, EF Core, PostgreSQL, MVC/Razor (until an ADR changes it).
- **Atomic commits**: every improvement, modification, or bug fix gets its own commit. Do not batch unrelated changes.
- **SDD first**: before implementing a feature, create or update a spec in `docs/specs/`. If there is a tradeoff, add an ADR in `docs/adr/`.
- **No secrets**: never commit real passwords, connection strings, API keys, encryption keys, or production data.
- **No generated artifacts**: do not commit `bin/`, `obj/`, `publish/`, local DB files, or exports.

## Repository map

| Path | Responsibility |
|---|---|
| `docs/specs/` | Product/behavior specs, acceptance criteria, edge cases |
| `docs/adr/` | Architecture decisions and tradeoffs |
| `docs/architecture.md` | Layer boundaries and dependency rules |
| `src/SantoExpedito.Domain/` | Entities, value objects, enums, domain rules, domain interfaces |
| `src/SantoExpedito.Application/` | Use cases, DTOs, validation, ports, orchestration |
| `src/SantoExpedito.Infrastructure/` | EF Core, PostgreSQL, Excel, auth/audit implementations |
| `src/SantoExpedito.Web/` | MVC/Razor UI, controllers, view models, formatting/presentation |
| `tests/` | Automated tests by layer |
| `scripts/` | Repeatable dev commands |
| `docker/` | Docker/compose artifacts (final phase) |

## Architecture rules

- Dependency direction: `Web -> Application -> Domain`; `Infrastructure -> Application/Domain` as implementation.
- Domain has no dependency on EF Core, ASP.NET, Excel libraries, or UI.
- Controllers are thin: validate/format request, call application use case, return view/result.
- No business rules in Razor views.
- Prefer typed ViewModels/DTOs over `ViewBag`/`ViewData` for feature data.
- Use explicit IDs/FKs; do not relate core entities by name strings.
- Use proper types: `DateOnly`/`DateTimeOffset`/UTC `DateTime` as specified, `decimal` for money, enums for status/plan.

## SDD workflow

1. **Spec** - write/update `docs/specs/NN-*.md` with behavior, validation, errors, and acceptance criteria.
2. **ADR** - record significant decisions in `docs/adr/NNNN-*.md`.
3. **Tests** - add or update tests for the behavior.
4. **Implement** - smallest change that satisfies the spec.
5. **Verify** - run format/build/tests relevant to the change.
6. **Commit** - one atomic commit with a clear message.

## Coding standards

- C# file-scoped namespaces, nullable enabled, explicit access modifiers.
- Keep methods small and names descriptive; avoid abbreviations except well-known ones (CPF, CEP, DTO).
- Format/validate all user-facing fields consistently; server-side validation is authoritative.
- Use async I/O for DB/file/network operations.
- Handle errors intentionally; no silent catch-all except at well-defined boundaries with logging.
- Add tests for new domain rules, validation, and bug fixes.

## Data and security

- Store secrets in environment variables or .NET User Secrets.
- Protect state-changing endpoints with antiforgery and authorization policies.
- Hash passwords with a strong password hasher; never store plain text.
- Audit data changes that drive notifications/history.
- Import/export must validate file type, size, columns, and row-level data.

## Definition of done

A change is done when:

- Spec/ADR updated if behavior/decision changed.
- Code is formatted and builds.
- Relevant tests pass; new behavior has coverage.
- No secrets or generated artifacts are staged.
- Commit message describes the single change.

## Commit convention

Use Conventional Commits, one change per commit:

- `chore: ...` tooling/repo setup
- `docs: ...` specs/ADRs/docs
- `feat: ...` new behavior
- `fix: ...` bug fix
- `refactor: ...` internal change without behavior change
- `test: ...` tests only

## Current phase

Phase 0: build the agent harness and SDD foundation before implementing product features.
