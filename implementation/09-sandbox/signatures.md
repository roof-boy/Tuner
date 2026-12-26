# Sandbox signatures

# 1. ScriptRunner

`internal class`

| Method | Parameters | Returns |
| --- | --- | --- |
| `RunAsync` | `RunRequest request`, `CancellationToken ct` | `Task<RunResult>` |

# 2. ScriptFetch

`internal class`

| Method | Parameters | Returns |
| --- | --- | --- |
| constructor | `IReadOnlySet<string> allowedHosts`, `int maxCalls`, `int maxResponseBytes` | |
| `FetchAsync` | `string url`, `ScriptRequestOptions? options`, `CancellationToken ct` | `Task<ScriptResponse>` |

# 3. Records

| Record | Properties |
| --- | --- |
| `ScriptRequestOptions` | `string Method`, `IReadOnlyDictionary<string, string> Headers`, `string? Body` |
| `ScriptResponse` | `int Status`, `bool Ok`, `IReadOnlyDictionary<string, string> Headers`, `string Body` |
