# Spec 01 - Domain

## Status

Draft

## Core entities

| Entity | Key fields | Notes |
|---|---|---|
| Client | Id, Name, CPF, Phone, Email, CEP, Address | Owns pets; has audit history |
| Pet | Id, ClientId, Name, Breed, Size, BirthDate/Age, Notes | FK to Client |
| Plan | Id, Type, Price, BathCount/Period rules | Types: Semanal, Quinzenal, Mensal |
| Subscription/ClientPlan | Id, ClientId, PlanType, StartDate, DueDate, Status | Tracks active plan cycle |
| Appointment | Id, PetId, ScheduledAt, Status, Type | Recurring or one-off |
| Payment/DueDate | Id, ClientId/SubscriptionId, Amount, DueDate, PaidAt, Status | Money as decimal |
| AuditEvent | Id, EntityType, EntityId, Action, Summary, Actor, CreatedAt | Drives notifications |

## Validation/formatting rules

| Field | Format | Rule |
|---|---|---|
| CPF | `000.000.000-00` | Validate digits; store normalized/encrypted as decided by ADR |
| Phone | `(00) 00000-0000` or `(00) 0000-0000` | Brazil DDD; store normalized digits |
| CEP | `00000-000` | Validate 8 digits |
| Email | lowercase trimmed | RFC-compatible basic validation |
| Currency | `pt-BR` decimal | `decimal(10,2)`; non-negative unless credit feature specified |
| Date | `dd/MM/yyyy` UI | Use typed date fields in domain/storage |

## Acceptance criteria

- [ ] No core relationship uses name strings as keys.
- [ ] Plan types include Semanal, Quinzenal, Mensal.
- [ ] Status values are enums, not free-form strings.
- [ ] Audit events capture create/update/delete/import actions.
