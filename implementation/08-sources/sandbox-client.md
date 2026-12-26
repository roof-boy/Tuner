# Script fetcher and sandbox client

Request and result types: [types](types.md).

# 1. Register IScriptRunner (port)

| Method | Parameters | Returns |
| --- | --- | --- |
| `RunAsync` | `ScriptRunRequest request`, `CancellationToken ct` | `Task<ScriptRunResult>` |

# 2. ScriptSourceFetcher (Application)

- Settings: script, allowed hosts, limits up to the server's maximum.
- Should pass only the secrets the definition lists.
- Input: project, environment and block keys, plus the previous values.
- Should refuse to save a script source when the sandbox is turned off.

# 3. SandboxClient (Infrastructure)

Implements `IScriptRunner` over gRPC on the Unix socket.

- Should use a 10 second deadline and a circuit breaker.
- Should map sandbox errors to `timeout`, `memory`, `error` or `unavailable`.
- Should replace any passed secret value found in logs or errors with `***`.

