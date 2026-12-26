# Sandbox

A separate process, `src/Api/Tuner.Sandbox`. Runs scripts and knows nothing else: no database, no keys. Milestone [M7](../milestones/m07-dynamic-sources.md).

| File | Builds |
| --- | --- |
| [protocol](protocol.md) | `Tuner.Sandbox.Protocol` and the gRPC host |
| [script-runner](script-runner.md) | `ScriptRunner`, Jint setup |
| [script-fetch](script-fetch.md) | `ctx.fetch` |
| [security-tests](security-tests.md) | Escapes and abuse |

- **Called by:** [Sources](../08-sources/sandbox-client.md) only

