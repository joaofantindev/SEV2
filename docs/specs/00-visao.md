# Spec 00 - Vision

## Status

Draft

## Context

Rebuild Santo Expedito as a maintainable pet grooming management system. The current system has useful workflows but accumulated technical debt and missing features.

## Scope

- In scope: client/pet management, plans, scheduling, payments, dashboard/reports, Excel import/export, notifications, auth, Docker delivery.
- Out of scope (initial): public customer portal, mobile app, online payments gateway, multi-tenant SaaS.

## Behavior

The system manages grooming clients, pets, recurring plans, appointments, and due dates. Users can import/export spreadsheet data and receive notification summaries for changed data.

## Acceptance criteria

- [ ] New codebase uses .NET 10, EF Core, PostgreSQL, MVC/Razor.
- [ ] All features have specs before implementation.
- [ ] Every change is committed atomically.
- [ ] Final delivery includes Docker setup.
