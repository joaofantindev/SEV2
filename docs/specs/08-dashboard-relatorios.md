# Spec 08 - Dashboard and Reports

## Status

Draft

## Behavior

- Dashboard shows key metrics: clients, pets, plans, appointments, payment status.
- Reports provide filterable/exportable operational views.
- DB/infra metrics shown only when accurate for PostgreSQL/runtime; avoid misleading hardcoded labels.

## Acceptance criteria

- [ ] Metrics use typed queries and tested calculations.
- [ ] Charts/tables handle empty states.
- [ ] Export/report formats are consistent with field formatting rules.
