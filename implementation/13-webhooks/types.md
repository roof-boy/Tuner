# Webhooks types

# 1. Enums

| Enum | Values |
| --- | --- |
| `WebhookDeliveryStatus` | `Pending`, `Delivered`, `Failed` |

# 2. Requests

| Record | Properties |
| --- | --- |
| `WebhookFilterDto` | `IReadOnlyList<Guid> EnvironmentIds`, `IReadOnlyList<string> BlockKeys`, `IReadOnlyList<ChangeKind> Kinds` |
| `RegisterWebhookRequest` | `Guid ProjectId`, `string Name`, `Uri Url`, `WebhookFilterDto Filter` |
| `UpdateWebhookRequest` | `Guid ProjectId`, `Guid WebhookId`, `string Name`, `Uri Url`, `WebhookFilterDto Filter`, `bool Enabled` |
| `ResendDeliveryRequest` | `Guid ProjectId`, `Guid WebhookId`, `Guid DeliveryId` |

# 3. Results

| Record | Properties |
| --- | --- |
| `IssuedWebhookDto` | `string SigningSecret`, `WebhookDto Webhook` |
| `WebhookDto` | `Guid Id`, `string Name`, `Uri Url`, `WebhookFilterDto Filter`, `bool Enabled`, `WebhookDeliveryStatus? LastDeliveryStatus`, `DateTimeOffset? LastDeliveryAt` |
| `WebhookDeliveryDto` | `Guid Id`, `string Body`, `WebhookDeliveryStatus Status`, `DateTimeOffset? NextAttemptAt`, `IReadOnlyList<DeliveryAttemptDto> Attempts` |
| `DeliveryAttemptDto` | `DateTimeOffset At`, `int? StatusCode`, `TimeSpan Duration`, `string? Error` |
| `WebhookSendResult` | `int? StatusCode`, `TimeSpan Duration`, `string? Error` |
