# ADR 0001 - Stack and Layered Architecture

- Status: Accepted
- Date: 2026-05-15

## Context

The legacy system is a .NET 9 MVC app with useful domain behavior but technical debt: weak typing in UI, string-based relationships, inconsistent formatting, and no automated harness.

## Decision

Rebuild as **.NET 10** with ASP.NET Core MVC/Razor, EF Core, PostgreSQL, and a layered architecture: Domain, Application, Infrastructure, Web. Use SDD and atomic commits.

## Alternatives considered

- Keep legacy and refactor incrementally - lower short-term cost, but carries debt and risky structure.
- Blazor/SPA rewrite - modern UX potential, but higher migration risk for this scope.

## Consequences

- Positive: clean boundaries, testability, explicit contracts, easier Dockerization.
- Negative: initial setup cost before visible features.
- Follow-up: scaffold solution and enforce boundaries with tests/review.
