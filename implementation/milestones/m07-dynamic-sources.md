# M7 Dynamic sources

**Goal:** blocks and fields filled from HTTP, SQL, other blocks and scripts.

## Steps

- [ ] 1. [Domain and storage](../08-sources/domain-and-storage.md)
- [ ] 2. [HTTP fetcher](../08-sources/fetchers.md)
- [ ] 3. [IDynamicResolver](../08-sources/dynamic-resolver.md)
- [ ] 4. [ISourceService](../08-sources/source-service.md)
- [ ] 5. [Dynamic step in delivery](../12-delivery/delivery-service.md)
- [ ] 6. [Scheduled fetch job](../08-sources/scheduled-fetch-job.md)
- [ ] 7. [SQL and reference fetchers](../08-sources/fetchers.md)
- [ ] 8. **Spike:** run the [design's sample script](../09-sandbox/script-runner.md) in Jint, with async `fetch` and every limit
- [ ] 9. Sandbox: [host](../09-sandbox/protocol.md), [runner](../09-sandbox/script-runner.md), [fetch](../09-sandbox/script-fetch.md), [security tests](../09-sandbox/security-tests.md)
- [ ] 10. [Script fetcher and sandbox client](../08-sources/sandbox-client.md)
- [ ] 11. [Endpoints](../08-sources/endpoints.md)
- [ ] 12. [Source pages](../15-dashboard-app/source-pages.md)

## Done when

- 100 simultaneous reads of an on-read block cause one fetch
- A failing source serves the last good value with `Tuner-Stale: true`
- The sandbox security tests pass: endless loop, memory bomb, private IP, DNS rebinding, CLR access

