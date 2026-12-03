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

- [x] Client CRUD works end-to-end, including multiple pets per client.
- [x] Search/filter does not break formatting.
- [x] Server-side validation rejects invalid CPF/phone/CEP/email and duplicate CPF.
- [x] Changes emit audit events.
- [x] Client details show plans, remaining baths, due date and next baths.
- [ ] Pet standalone CRUD/detail and explicit cascade/soft-delete rule.
