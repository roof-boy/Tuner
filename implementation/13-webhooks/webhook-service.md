# IWebhookService

# 1. Register IWebhookService

| Method | Takes | Returns |
| --- | --- | --- |
| `RegisterAsync` | project id, name, URL, filters | `WebhookDto` and signing secret |
| `UpdateAsync` | webhook id, name, URL, filters, enabled | `WebhookDto` |
| `RemoveAsync` | webhook id | nothing |
| `RotateSecretAsync` | webhook id | new signing secret |
| `ListAsync` *(read)* | project id | list of `WebhookDto` |
| `ListDeliveriesAsync` *(read)* | webhook id, `PageRequest` | page with attempts |
| `ResendAsync` | delivery id | nothing |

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

