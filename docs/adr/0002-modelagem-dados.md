# ADR 0002 - Domain Modeling and Data Integrity

- Status: Accepted
- Date: 2026-05-15

## Context

Legacy data relates records by names/strings and stores dates/status as strings, causing integrity and consistency bugs.

## Decision

Use explicit numeric IDs and foreign keys. Use strong types: enums for plan/status, `decimal` for money, date/time types for schedules and due dates. Add audit/change events for modified-data notifications.

## Alternatives considered

- Preserve string-based model for easier migration - rejected due to integrity risk.
- Event sourcing everywhere - too complex for current scope.

## Consequences

- Positive: integrity, simpler queries, safer refactors.
- Negative: migration/import mapping requires care.
- Follow-up: define import mapping and migration/ETL spec before legacy data import.
