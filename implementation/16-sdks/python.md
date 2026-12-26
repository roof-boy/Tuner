# Python SDK

`sdks/python`, package `dottuner`. Python 3.10+. Uses httpx, httpx-sse and platformdirs.

# 1. Public

| Member | Does |
| --- | --- |
| `Tuner(options)` | for normal code; updates in a background thread |
| `AsyncTuner(options)` | for asyncio |
| `.start()`, `.close()` | also as `with` and `async with` |
| `.get(block)` | read-only mapping |
| `.info(block)` | version, shadow, stale |
| `.on_change(handler)` | returns a function that stops it |

# 2. Modules

`_http.py`, `_live.py`, `_poller.py`, `_update_loop.py`, `_disk_cache.py`, `_options.py`

- Put the decisions (ignore, fetch, back off) in one module without I/O. The two clients then share them.
- The background thread should be a daemon. After a fork, should start again in the child, since many Python servers fork.

# 3. Optional: `dottuner[pydantic]`

- `TunerSettingsSource`, a source for pydantic-settings.

# 4. Tests

- pytest on 3.10 to 3.13, mypy, Ruff, plus the [conformance runner](conformance.md) for both clients

