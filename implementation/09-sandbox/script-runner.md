# ScriptRunner

Exact signatures: [signatures](signatures.md).

# 1. RunAsync

Takes a `RunRequest`, returns a `RunResult`.

- Should make a new Jint engine for every run and throw it away after.
- Should load the script as a module and call its default export with `ctx`.
- `ctx` holds `input`, `secrets`, `fetch` and `log`. Nothing else.
- Should require a plain JSON object as the result, up to 256 KB.
- Should keep up to 100 log lines of 1,000 characters.

# 2. Limits

| Limit | Default |
| --- | --- |
| Time | 5 s |
| Memory | 32 MB |
| Statements | 1 million |
| Recursion | 64 |
| CLR access | off |

- The time limit should cover the whole run, awaits included. Jint's `TimeoutInterval` covers one engine call; its docs point to `OperationDeadlineConstraint` and `PromiseTimeout` for the rest.

# 3. Spike first

Jint's promise and Task support is marked experimental. Before building the rest, prove that:

- [ ] The sample script from design 10.2 runs, with `await ctx.fetch(…)`
- [ ] An endless `await` loop is stopped by the time limit
- [ ] The memory limit holds during async work

If one of these fails, the fallback is a synchronous `ctx.fetch`, which changes only the script's shape.

