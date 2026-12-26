# Sandbox security tests

Run against the real container, on every change to Sources or the sandbox.

| Test | Expect |
| --- | --- |
| `while (true) {}` | `timeout` |
| Endless loop of awaits | `timeout` |
| Growing array | `memory`, and the next run works |
| Deep recursion | `error` |
| Slow regular expression | `timeout` |
| Reach a .NET type through `ctx` | `error` |
| Set a global, read it in the next run | not there |
| Fetch a host that isn't allowed | refused |
| Fetch `169.254.169.254` | refused |
| Host that resolves to a public address, then a private one | refused |
| Redirect to a private address | refused |
| Script that logs its secret | `***` on the server side |
| Kill the process during a run | `unavailable`, then recovers |

