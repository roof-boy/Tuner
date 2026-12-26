# Observability

Project `Tuner.ServiceDefaults`. Set up basics in M0 and add each metric with its feature.

# 1. AddTunerDefaults

- Traces: ASP.NET Core, HttpClient, Npgsql, StackExchange.Redis, gRPC, plus Tuner's own source.
- Logs: JSON to the console and OTLP, with project, environment, block, actor and trace id.
- Metrics over OTLP. Prometheus users scrape a Collector ([why](../decisions.md)).

# 2. Metrics

| Metric | Added with |
| --- | --- |
| `tuner_outbox_pending` | [outbox](../00-foundations/outbox.md) |
| `tuner_delivery_requests_total`, `tuner_delivery_duration_seconds` | [delivery service](../12-delivery/delivery-service.md) |
| `tuner_live_connections`, `tuner_change_propagation_seconds` | [live channel](../12-delivery/live-channel.md) |
| `tuner_source_fetch_total`, `tuner_source_fetch_duration_seconds` | [resolver](../08-sources/dynamic-resolver.md) |
| `tuner_sandbox_runs_total` | [sandbox client](../08-sources/sandbox-client.md) |
| `tuner_webhook_deliveries_total` | [webhook delivery](../13-webhooks/delivery.md) |

- Never use instance ids, token ids or block names as labels.

# 3. Alerts (Grafana JSON, M10)

- p95 delivery above 50 ms
- p95 propagation above 5 s
- More than 100 outbox messages waiting for 1 minute

# 4. Trace across the outbox

- The dispatcher should continue the trace stored with the message, so one trace runs from the click to the SSE write.

