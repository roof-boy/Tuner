# Webhook delivery

Request and result types: [types](types.md).

# 1. WebhookFanout (outbox consumer)

- Consumes `ChangeNotice`.
- Should add one `WebhookDelivery` per matching, enabled webhook. Sends nothing itself.
- The body is `ChangeNotice.ToWire()`, stored as text.

# 2. WebhookDeliveryJob

Every 2 seconds, in the `worker` role.

- Should claim due deliveries with `FOR UPDATE SKIP LOCKED`, up to 20 at once.
- Should send outside the transaction, then record the attempt.
- One slow receiver should not use more than 2 of the 20.

# 3. Register IWebhookSender (port)

| Method | Parameters | Returns |
| --- | --- | --- |
| `SendAsync` | `Uri url`, `string body`, `IReadOnlyDictionary<string, string> headers`, `CancellationToken ct` | `Task<WebhookSendResult>` |

- Should use [`GuardedHttpHandler`](../08-sources/fetchers.md), a 10 second timeout and no redirects.
- Any 2xx is a success.
- No retry handler on this client. The job does the retries, and each one belongs in the log.
- The handler lives in `Tuner.Infrastructure`, so Webhooks doesn't depend on Sources.

# 4. WebhookSigner

| Header | Value |
| --- | --- |
| `Tuner-Delivery-Id` | delivery id |
| `Tuner-Timestamp` | Unix seconds of this attempt |
| `Tuner-Signature` | `v1=` + hex HMAC-SHA256 of `timestamp + "." + body` |

- Each retry gets a new timestamp, or receivers would refuse it after 5 minutes.

# 5. Tests

- A fixed signature example that also goes in the docs
- The full retry table with a fake clock

