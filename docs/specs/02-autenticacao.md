# Spec 02 - Authentication and Authorization

## Status

In progress (MVP)

## Behavior

- Cookie-based authentication for admin users.
- Login lockout/rate limit for brute-force protection.
- Roles/policies: at minimum Admin and SuperAdmin.
- Sensitive pages/actions require authorization.
- Connection strings and seed credentials come from environment variables or an ignored `.env`, never from committed files.
- Responses include defensive security headers.

## Acceptance criteria

- [x] Passwords hashed with PBKDF2-SHA256 and per-user salt.
- [x] No credentials/secrets in source.
- [x] CSRF protection on state-changing forms.
- [x] Authorization enforced server-side.
- [x] Login attempts limited per client IP.
- [x] `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy` and `Permissions-Policy` headers set.
- [ ] Account lockout and audit events for failed logins.
