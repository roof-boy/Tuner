# Webhooks internals

# 1. Webhook

`internal class`, `AggregateRoot`

| Property | Type |
| --- | --- |
| `ProjectId` | `Guid` |
| `Name` | `string` |
| `Url` | `Uri` |
| `SecretId` | `Guid` |
| `EnvironmentIds` | `IReadOnlySet<Guid>` |
| `BlockKeys` | `IReadOnlySet<string>` |
| `Kinds` | `IReadOnlySet<string>` |
| `Enabled` | `bool` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Update` | `string name`, `Uri url`, `IReadOnlySet<Guid> environmentIds`, `IReadOnlySet<string> blockKeys`, `IReadOnlySet<string> kinds`, `bool enabled` | `Result` |
| `ReplaceSecret` | `Guid secretId` | `void` |
| `Matches` | `Guid projectId`, `Guid environmentId`, `string blockKey`, `string kind` | `bool` |

# 2. WebhookDelivery

`internal class`, `AggregateRoot`

| Property | Type |
| --- | --- |
| `WebhookId` | `Guid` |
| `Body` | `string` |
| `Status` | `WebhookDeliveryStatus` |
| `Attempts` | `IReadOnlyList<DeliveryAttempt>` |
| `NextAttemptAt` | `DateTimeOffset?` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Create` *(static)* | `Guid webhookId`, `string body`, `DateTimeOffset now` | `WebhookDelivery` |
| `Record` | `DeliveryAttempt attempt` | `void` |

# 3. IWebhookRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetAsync` | `Guid projectId`, `Guid webhookId`, `CancellationToken ct` | `Task<Webhook?>` |
| `ListAsync` | `Guid projectId`, `CancellationToken ct` | `Task<IReadOnlyList<WebhookDto>>` |
| `ListEnabledAsync` | `Guid projectId`, `CancellationToken ct` | `Task<IReadOnlyList<Webhook>>` |
| `Add` | `Webhook webhook` | `void` |
| `RemoveAsync` | `Webhook webhook`, `CancellationToken ct` | `Task` |

# 4. IDeliveryRepository

`internal interface`

| Method | Parameters | Returns |
| --- | --- | --- |
| `GetAsync` | `Guid webhookId`, `Guid deliveryId`, `CancellationToken ct` | `Task<WebhookDelivery?>` |
| `ListAsync` | `Guid webhookId`, `PageRequest page`, `CancellationToken ct` | `Task<Page<WebhookDeliveryDto>>` |
| `ClaimDueAsync` | `DateTimeOffset now`, `int limit`, `int limitPerWebhook`, `CancellationToken ct` | `Task<IReadOnlyList<WebhookDelivery>>` |
| `Add` | `WebhookDelivery delivery` | `void` |
| `TrimAsync` | `DateTimeOffset olderThan`, `CancellationToken ct` | `Task<int>` |

# 5. WebhookSigner

`internal static class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `Sign` *(static)* | `string secret`, `long timestamp`, `string body` | `string` |

# 6. WebhookFanout

`internal class`, `IIntegrationEventConsumer<ChangeNotice>`

| Method | Parameters | Returns |
| --- | --- | --- |
| `ConsumeAsync` | `ChangeNotice integrationEvent`, `CancellationToken ct` | `Task` |

# 7. Records

| Record | Properties |
| --- | --- |
| `DeliveryAttempt` | `DateTimeOffset At`, `int? StatusCode`, `TimeSpan Duration`, `string? Error` |
