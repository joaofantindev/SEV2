# Spec 09 - Cadastro / Clientes parity increment

## Status

In progress (MVP increment)

## Context

The V2 MVP has isolated client, pet and plan CRUD, but the legacy workflow registers a
responsible client and all of their pets in a single cadastro, deriving plan, value and
bath schedule from that same submission. This spec defines the first parity increment for
that flow. It complements specs 03 and 04 and does not replace them.

## Behavior

1. **Cadastro (single submission)**
   - One responsible client (`responsavel`) is created with one or more pets.
   - Client fields: name, CPF, phone, email, CEP, address and complementary address fields.
   - Pet fields: name, species/breed, age or birth date, size, observations, plan type
     (`Semanal`, `Quinzenal`, `Mensal`), `taxidog`, `tosa` and `valor`.
   - All user-facing fields are formatted on input and validated authoritatively on the
     server before any write.
2. **Derived data**
   - Saving a cadastro creates the subscription/plan link and the first payment/vencimento
     according to the plan rules.
   - Bath dates (`DatasBanho`) and recurring appointments are generated from the selected
     plan cycle and chosen bath weekdays, applying the Sunday adjustment rule.
   - Generation is idempotent: repeating the same request must not duplicate future
     appointments or payments.
3. **Client list / details / edit**
   - Listing shows formatted CPF/phone and searchable client name.
   - Details show `banhos restantes`, `vencimento`, `próximos banhos` and `DatasBanho`
     for every pet.
   - Editing must preserve historical subscriptions, payments and appointments; only the
     mutable client/pet attributes are updated. Any exception to this requires an ADR.
4. **Audit**
   - Create/update of client and pets emits audit events so notification summaries count
     the affected clients and changed data.

## Validation and edge cases

- Duplicate/invalid CPF: reject with a field-level error, never persist raw invalid data.
- CEP/phone/email/currency: normalize before persistence, reformat on display.
- Two pets with the same bath weekday: allowed, but appointments are per pet.
- Sunday bath day: apply the documented adjustment rule from spec 04.
- Month shorter than the selected due day: deterministic fallback from spec 04.
- Plan change mid-cycle: keep the current cycle untouched; create a new cycle only when
  explicitly requested (ADR required before implementation).

## Acceptance criteria

- [x] Cadastro creates one client with multiple pets in one transaction.
- [x] Server-side validation rejects invalid CPF/CEP/phone/email/value with clear messages.
- [x] Subscription, vencimento and bath appointments are derived from the plan rules.
- [x] Re-submitting the same cadastro does not duplicate derived records.
- [x] Client details show remaining baths, due date, next baths and bath dates.
- [x] Editing a client preserves historical subscriptions/payments/appointments.
- [x] Relevant changes emit audit events for notifications.
- [x] Automated tests cover CPF, formatters and plan rules; `dotnet build` is clean.
- [ ] Visual bath-day calendar (currently a capped text field with client/server validation).
- [ ] CPF encryption at rest (deferred by ADR 0005).
