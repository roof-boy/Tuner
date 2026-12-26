# TypeScript SDK

`sdks/typescript`, package `@dottuner/client`. Node.js 20+, ESM and CJS, no runtime dependencies.

# 1. Public

| Member | Does |
| --- | --- |
| `createTuner(options)` | checks options, returns a client |
| `client.start()` | promise for the first values |
| `client.get<T>(block)` | current values |
| `client.info(block)` | version, shadow, stale |
| `client.on("change", handler)` | returns a function that stops it |
| `client.close()` | stops everything |

# 2. Files

| File | Holds |
| --- | --- |
| `http.ts` | fetch, headers, ETags |
| `sse.ts` | parser over the fetch stream, handles chunks split anywhere |
| `live.ts`, `poller.ts`, `updateLoop.ts` | as in [.NET](dotnet-client.md) |
| `diskCache.ts` | temporary file, then rename |

- Timers should use `unref()`, so the SDK never keeps a process alive.
- Values should be frozen before they are handed out.

# 3. Tests

- Vitest, plus the [conformance runner](conformance.md) on Node 20 and 22

