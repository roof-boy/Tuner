# Dashboard consumers

Exact signatures: [internals](internals.md).

Outbox consumers. Each changes only this module's tables.

# 1. ReviewQueueConsumer (M5)

| Event | Effect |
| --- | --- |
| `ChangeRequestOpenedEvent` | add a row with project, environment, reviewer role, author |
| `ChangeRequestApprovedEvent`, `ChangeRequestDeniedEvent`, `ChangeRequestWithdrawnEvent` | remove the row |

# 2. AlertConsumer

| Event | Alert | Milestone |
| --- | --- | --- |
| `OutboxMessageParkedEvent` | instance: an event couldn't be delivered | M4 |
| `BreakGlassUsedEvent` | project: shown to the environment's reviewers | M5 |
| `SourceFailingEvent` | project: a source fails again and again | M7 |
| `SourceRecoveredEvent` | clears the one above | M7 |

- Should keep one open alert per cause, with a counter, not one per event.

# 3. If the queue looks wrong

- `RebuildReviewQueue` should refill the table from `IChangeService.ListAsync`. Runs at startup when the table is empty.

