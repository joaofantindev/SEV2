# Spec 05 - Payments and Due Dates

## Status

Draft

## Behavior

- Each plan cycle has due date/payment status.
- Statuses are explicit enums (e.g., Pending, Paid, Overdue, Canceled).
- Overdue is computed deterministically from due date and current date/time.
- Renewal creates/updates cycle according to plan rules.

## Acceptance criteria

- [ ] Weekly/biweekly/monthly plans calculate due dates correctly.
- [ ] Money values use decimal and pt-BR formatting.
- [ ] Payment status changes are audited.
