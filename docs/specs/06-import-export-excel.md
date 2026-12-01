# Spec 06 - Excel Import and Export

## Status

Draft

## Import

- Accept `.xlsx` uploads only (size limit defined in implementation).
- Provide downloadable template for clients/pets.
- Validate headers, required columns, field formats, duplicates, and plan types.
- Show preview and row-level errors before final commit.
- Import writes audit events and notification data.

## Export

- Export clients/pets to `.xlsx`.
- Respect current filters/search where applicable.
- Format CPF/phone/CEP/currency/date fields in output.
- Include metadata row/sheet name with generation timestamp.

## Errors

| Case | Expected result |
|---|---|
| Wrong extension | Reject with user-safe message |
| Missing required column | Reject file, list missing columns |
| Invalid row value | Report row/column/error; no silent corruption |
| Duplicate key | Define merge/skip/fail strategy in implementation spec |

## Acceptance criteria

- [ ] User can upload Excel and import valid clients/pets.
- [ ] Invalid rows are reported clearly.
- [ ] User can export current data to Excel.
