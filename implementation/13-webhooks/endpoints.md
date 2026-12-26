# Webhooks endpoints

Prefix: `/projects/{projectId}/webhooks`. All need `Admin`.

| Route | Calls |
| --- | --- |
| `GET /` | `IWebhookService.ListAsync` |
| `POST /` | `IWebhookService.RegisterAsync` |
| `PUT /{webhookId}` | `IWebhookService.UpdateAsync` |
| `DELETE /{webhookId}` | `IWebhookService.RemoveAsync` |
| `POST /{webhookId}/rotate-secret` | `IWebhookService.RotateSecretAsync` |
| `GET /{webhookId}/deliveries` | `IWebhookService.ListDeliveriesAsync` |
| `POST /{webhookId}/deliveries/{deliveryId}/resend` | `IWebhookService.ResendAsync` |

