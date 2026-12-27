# Fetchers

Request and result types: [types](types.md).

# 1. Register ISourceFetcher

| Method | Parameters | Returns |
| --- | --- | --- |
| `FetchAsync` | `FetchContext context`, `CancellationToken ct` | `Task<FetchOutcome>` |

Property: `SourceKind Kind`

- One class per kind, picked by `Kind`. A fetcher only gets data. Mapping and validation happen in [the resolver](dynamic-resolver.md).

# 2. HttpSourceFetcher

- Settings: method, URL, headers, body. `{{secrets.name}}` is allowed in headers and body, not in the URL.
- Mapping: JSON path to field.
- Limits: 10 seconds, 1 MB, 3 redirects, each redirect checked again.
- Should send through `GuardedHttpHandler`.

# 3. GuardedHttpHandler (`Tuner.Infrastructure`)

Also used by webhooks.

- Should resolve the host, check the address, and connect to that same address. That stops DNS rebinding.
- Should always refuse link-local addresses, which includes cloud metadata services.
- Should refuse private ranges unless the operator's allowlist setting includes them.

# 4. SqlSourceFetcher

- Settings: engine (PostgreSQL or SQL Server), secret with the connection string, query.
- Should read the first row only, and map columns to fields.
- Should run in a read-only transaction where the engine has one, with a 10 second timeout, and roll back.
- The dashboard should tell people to use a read-only login. Query checks alone aren't a safeguard.

# 5. ReferenceSourceFetcher

- Settings: block in the same project, field paths.
- Calls: `IConfigBlockService.ResolveStaticAsync`
- A secret field can only feed a secret field.
- A block can't refer to another dynamic field. That rules out loops.

# 6. ReferenceChangeConsumer

- Consumes ConfigStore's change notices. Refreshes blocks that refer to the changed one.

