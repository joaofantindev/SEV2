# Spec 03 - Clients and Pets

## Status

Draft

## Behavior

- Create, list, search, view, edit, and delete clients.
- Client can have one or more pets.
- Pet data includes grooming/health fields with proper validation and formatting.
- Deleting client/pet follows explicit cascade/soft-delete rule defined before implementation.

## Field formatting

All user-facing fields must be formatted and validated: name, CPF, phone, CEP, address, email, pet age/date, currency, plan dates.

## Acceptance criteria

- [ ] Client and pet CRUD works end-to-end.
- [ ] Search/filter does not break formatting.
- [ ] Server-side validation rejects invalid formatted values.
- [ ] Changes emit audit events.
