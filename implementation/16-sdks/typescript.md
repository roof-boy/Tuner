# TypeScript SDK

`sdks/typescript`, package `@dottuner/client`. Node.js 20+, ESM and CJS, no runtime dependencies.

# 1. Public

| Member | Parameters | Returns |
| --- | --- | --- |
| `createTuner` | `options: TunerOptions` | `TunerClient` |
| `client.start` | none | `Promise<void>`, done at the first values |
| `client.get<T>` | `block: string` | `Readonly<T>` |
| `client.info` | `block: string` | `BlockInfo` |
| `client.on` | `event: "change"`, `handler: (change: BlockChange) => void` | `() => void`, stops it |
| `client.close` | none | `Promise<void>` |

| Type | Properties |
| --- | --- |
| `BlockInfo` | `version: string`, `shadowId: string \| null`, `isStale: boolean` |
| `BlockChange` | `block: string`, `old: BlockInfo \| null`, `new: BlockInfo` |

- `TunerOptions` has the same options as [.NET](dotnet-signatures.md), in camelCase.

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

