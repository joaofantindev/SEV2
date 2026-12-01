# Spec 02 - Authentication and Authorization

## Status

Draft

## Behavior

- Cookie-based authentication for admin users.
- Login lockout/rate limit for brute-force protection.
- Roles/policies: at minimum Admin and SuperAdmin.
- Sensitive pages/actions require authorization.

## Acceptance criteria

- [ ] Passwords hashed with strong algorithm.
- [ ] No credentials/secrets in source.
- [ ] CSRF protection on state-changing forms.
- [ ] Authorization enforced server-side.
