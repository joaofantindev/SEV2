# ADR 0003 - Excel Import and Export

- Status: Accepted
- Date: 2026-05-15

## Context

The system needs spreadsheet upload for clients/pets and export capability. Excel handling must not leak into domain logic.

## Decision

Implement Excel import/export behind Application ports with Infrastructure adapters. Import requires `.xlsx`, template version/columns, row validation, preview, and error report. Export generates `.xlsx` from typed queries with formatted columns.

## Alternatives considered

- CSV only - simpler, but user asked for Excel.
- Direct controller-to-library code - fast, but violates boundaries and testability.

## Consequences

- Positive: testable use cases, replaceable library, clear validation.
- Negative: more initial plumbing.
- Follow-up: choose Excel library during implementation; default candidate is ClosedXML unless constraints require another.
