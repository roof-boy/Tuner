# Webhooks domain and storage

Exact signatures: [internals](internals.md), [types](types.md).

# 1. Webhook (Core)

| Member | Rules |
| --- | --- |
| `ProjectId`, `Name`, `Url` | HTTPS, or HTTP when the operator allows it |
| `SecretId` | signing secret, in Secrets |
| `Environments`, `Blocks`, `Kinds` | empty means all |
| `Enabled` | |
| `Matches(notice)` | all three filters |

# 2. WebhookDelivery (Core)

| Member | Rules |
| --- | --- |
| `Id` | sent as `Tuner-Delivery-Id` |
| `WebhookId`, `Body` | the exact text that gets signed |
| `Status` | pending, delivered, failed |
| `Attempts` | time, status code, duration, error |
| `NextAttemptAt` | |
| `Record(attempt)` | sets status and next attempt |

- Waits: 10 s, 1 min, 5 min, 30 min, 2 h, 6 h, 12 h. Then failed.

# 3. Repositories

- `IWebhookRepository`: `GetAsync`, `ListAsync`, `ListEnabledAsync`, `Add`, `RemoveAsync`
- `IDeliveryRepository`: `GetAsync`, `ListAsync`, `ClaimDueAsync`, `Add`, `TrimAsync`

# 4. Tables

`webhooks.registrations`, `webhooks.deliveries`, `webhooks.attempts`. Deliveries are kept 30 days.

