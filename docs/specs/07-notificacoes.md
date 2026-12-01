# Spec 07 - Notifications

## Status

Draft

## Context

The topbar notification button currently has no behavior. It should show modified data summary.

## Behavior

- Clicking notification opens a panel/popover.
- Panel shows:
  - number of clients modified/created/imported in the notification window
  - number of changed data events (or detailed total) as specified
  - recent change summary list (optional but useful)
  - **Clear** button
- Clear resets the current user's notification counter/state.

## Counting rule (to confirm during implementation)

Default proposal: count audit events since last clear, grouped as:
- `Clientes afetados`: distinct client IDs touched
- `Dados modificados`: total change events

## Acceptance criteria

- [ ] Notification button has visible unread/changed count when > 0.
- [ ] Clicking shows requested totals.
- [ ] Clear button resets state and UI updates.
- [ ] State persists across reload/restart through audit/ack storage.
