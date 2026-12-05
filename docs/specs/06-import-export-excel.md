# Spec 06 - Excel Import and Export

## Status

Implemented (MVP)

## Import

- Accept `.xlsx` uploads only (size limit defined in implementation).
- Provide downloadable template for clients/pets.
- Validate headers, required columns, field formats, duplicates, and plan types.
- Show preview and row-level errors before final commit.
- Repeating the same CPF inside one file updates the same client instead of duplicating it; the last row wins for mutable fields and pets/plans are merged.
- Import writes per-client audit events and notification data.

## Export

- Export clients/pets to `.xlsx`.
- Respect current filters/search where applicable.
- Format CPF/phone/CEP/currency/date fields in output.
- Text cells that could be interpreted as formulas are escaped before export.

## Errors

| Case | Expected result |
|---|---|
| Wrong extension | Reject with user-safe message |
| Missing required column | Reject file, list missing columns |
| Invalid row value | Report row/column/error; no silent corruption |
| Duplicate key | Define merge/skip/fail strategy in implementation spec |

## Acceptance criteria

- [x] User can upload Excel and import valid clients/pets.
- [x] Invalid rows are reported clearly.
- [x] User can export current data to Excel.
- [x] Duplicate CPF rows in a single file are merged, not duplicated.
