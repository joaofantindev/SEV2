# ADR 0004 - Notifications and Audit Trail

- Status: Accepted
- Date: 2026-05-15

## Context

The notification button currently has no behavior. The requested behavior is to show number of clients and changed data, with a clear button.

## Decision

Create an audit/change event log for create/update/delete/import actions affecting client/pet/payment/scheduling data. Notification center queries unread/uncleared events since last clear and displays totals. "Clear" records a user-scoped acknowledgement timestamp or clears relevant notification state.

## Alternatives considered

- Ad-hoc counters in memory - lost on restart and not auditable.
- Only count modified clients - misses non-client data changes requested by user.

## Consequences

- Positive: auditable, testable, restart-safe.
- Negative: requires disciplined event writing in use cases.
- Follow-up: spec must define exact counting rules ("clients and changed data").
