# ADR 0005 - CPF storage and validation

## Status

Accepted (MVP)

## Context

The legacy app encrypted CPF with AES and stored the Base64 result in a `varchar(14)`
column. A 14-character CPF becomes roughly 24 Base64 characters, so the legacy schema
could truncate or reject the value. Reads also decrypted tracked entities in place, which
risked persisting plaintext later. The V2 spec asked for an explicit decision.

## Decision

For the MVP, the V2 stores CPF as normalized formatted text (`000.000.000-00`) and
validates the two check digits on the server and in the browser. Search, import merge and
display all use the same canonical representation. Access is protected by authentication,
authorization and database access controls.

Encryption at rest is intentionally deferred. Implementing it correctly requires a
deterministic lookup value (for search and import) plus key management and a migration of
existing rows, which is larger than the MVP parity increment.

## Consequences

- CPF is readable to anyone with direct database access, so database credentials and
  backups must be protected.
- Validation is now authoritative: invalid or repeated-digit CPFs are rejected.
- A future ADR can add application-level encryption with a keyed hash column without
  changing the UI contract, because the canonical formatted value is centralized in
  `Formatters.FormatCpf` / `CpfValidator`.
- A unique index on CPF remains a follow-up once existing data is cleaned.
