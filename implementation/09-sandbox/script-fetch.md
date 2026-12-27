# ScriptFetch

Exact signatures: [signatures](signatures.md).

The only way out of the sandbox.

# 1. FetchAsync

- Should offer the small part of web `fetch` that scripts need: method, headers, body; `status`, `ok`, `headers`, `json()`, `text()`.
- Should allow only HTTPS on port 443, and only hosts on the script's allowlist.
- Should resolve the host, refuse private and link-local addresses unless allowlisted, and connect to the checked address.
- Should check every redirect again, at most 3.
- Limits per run: 10 calls, 1 MB per response. Time counts towards the script's limit.

# 2. Why not share GuardedHttpHandler

- The sandbox may not reference `Tuner.Infrastructure`. Put the address check itself in `Tuner.Sandbox.Protocol` and use it from both.

