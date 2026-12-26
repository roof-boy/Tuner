# IWebhookService

Request and result types: [types](types.md).

# 1. Register IWebhookService

| Method | Parameters | Returns |
| --- | --- | --- |
| `RegisterAsync` | `RegisterWebhookRequest request`, `CancellationToken ct` | `Task<Result<IssuedWebhookDto>>` |
| `UpdateAsync` | `UpdateWebhookRequest request`, `CancellationToken ct` | `Task<Result<WebhookDto>>` |
| `RemoveAsync` | `Guid projectId`, `Guid webhookId`, `CancellationToken ct` | `Task<Result>` |
| `RotateSecretAsync` | `Guid projectId`, `Guid webhookId`, `CancellationToken ct` | `Task<Result<string>>` |
| `ListAsync` *(read)* | `Guid projectId`, `CancellationToken ct` | `Task<Result<IReadOnlyList<WebhookDto>>>` |
| `ListDeliveriesAsync` *(read)* | `Guid projectId`, `Guid webhookId`, `PageRequest page`, `CancellationToken ct` | `Task<Result<Page<WebhookDeliveryDto>>>` |
| `ResendAsync` | `ResendDeliveryRequest request`, `CancellationToken ct` | `Task<Result>` |

# 2. Implement IWebhookService

Calls: `IWebhookRepository`, `IDeliveryRepository`, `ISecretService`, `IAuditWriter`

## 2.1 RegisterAsync

- Should make a random 32 byte secret, store it with `ProtectAsync`, and return it once.

## 2.2 UpdateAsync

- Pending deliveries go to the new URL.

## 2.3 RemoveAsync

- Should delete the secret and pending deliveries.

## 2.4 RotateSecretAsync

- Takes effect at once, also for retries.

## 2.5 ListAsync

- Should show the last delivery's outcome.

## 2.6 ListDeliveriesAsync

- Newest first.

## 2.7 ResendAsync

- Should make a **new** delivery with the same body. Receivers refuse ids they have seen.

