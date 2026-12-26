# End-to-end and load tests

# 1. Playwright flows (against Compose)

- [ ] Set up the first admin, sign in with TOTP
- [ ] Create a project, schema and block, publish
- [ ] Request, approve, and see the new value in an SDK
- [ ] Start a shadow, commit it
- [ ] Roll a shadow back, and the SDK returns to live
- [ ] Break glass shows an alert

# 2. Load

| Test | Tool | Target |
| --- | --- | --- |
| Cached reads | k6 | p95 under 50 ms |
| 1,000 streams, then publish | .NET harness | everyone has the new value within 5 s |
| 900 streams for an hour | .NET harness | memory stays flat in 512 MiB |
| Restart the server under load | .NET harness | all clients back within 60 s |

- Run on a 2 vCPU, 4 GB machine, the size the design promises.

