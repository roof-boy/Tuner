# Outbox

Exact signatures: [common-signatures](common-signatures.md), [infrastructure-signatures](infrastructure-signatures.md).

Contracts in `Tuner.Application.Common`, classes in `Tuner.Infrastructure`.

# 1. Tables

| Table | Columns |
| --- | --- |
| `outbox.messages` | id, occurred_at, type, payload jsonb, trace_context, dispatched_at, attempts, next_attempt_at, parked_at |
| `outbox.receipts` | message_id, consumer, consumed_at |

# 2. Implement IOutbox

## 2.1 Append

- Should add a row in the current transaction. Throws when no operation is running.
- Should store the current trace context.
- Should issue `NOTIFY tuner_outbox` once per transaction.

# 3. Implement OutboxDispatcher

A `BackgroundService`, active in the `worker` role.

- Should `LISTEN tuner_outbox` and also poll every second.
- Should claim a batch with `FOR UPDATE SKIP LOCKED`, ordered by id.
- Should run each matching `IIntegrationEventConsumer<T>` once per message, and write a receipt in the consumer's own transaction.
- Should skip consumers that already have a receipt.
- Should back off on failure, and park the message after 10 attempts.
- Should append an `OutboxMessageParkedEvent` when parking. The dashboard turns it into an alert.
- Should set `dispatched_at` when every consumer is done.

# 4. Implement IOutboxReader

## 4.1 ReadSinceAsync

- Takes a message id, returns the `ChangeNotice`s after it.
- Should start 10 seconds **before** the given id. Ids are made before commit, so a slow transaction can land behind a faster one. Duplicates are harmless.
- Should return "gap" when the id is older than what is kept.

# 5. Clean-up

- A job deletes dispatched messages after 24 hours, never parked ones.

# 6. Tests

- A consumer that fails once runs again; the others don't
- Two dispatchers never handle one message twice

