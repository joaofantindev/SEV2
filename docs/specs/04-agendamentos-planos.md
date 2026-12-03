# Spec 04 - Plans and Scheduling

## Status

Draft

## Plan types

| Type | Expected cycle | Notes |
|---|---|---|
| Semanal | 7 days | New plan option requested |
| Quinzenal | 15 days | Existing behavior, normalize rules |
| Mensal | 30 days / monthly cycle | Existing behavior, define exact rule in implementation spec |

## Behavior

- Client/subscription stores selected plan type.
- Recurring appointments are generated based on plan rules and selected bath days.
- Sunday rule remains configurable/domain rule; default behavior must be specified and tested.
- Due date/payment cycle aligns with plan type.

## Edge cases

- Month shorter than selected day: define deterministic fallback.
- Plan change mid-cycle: create new cycle or adjust current; requires ADR/spec detail before implementation.
- Imported data with unknown plan value: reject row with clear error.

## Acceptance criteria

- [x] UI and domain accept Semanal, Quinzenal, Mensal.
- [x] Due date calculation is tested per plan type.
- [x] Appointment generation is idempotent by subscription + pet + date.
- [ ] Appointment generation persistence is covered by an automated integration test.
