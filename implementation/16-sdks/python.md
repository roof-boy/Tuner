# Python SDK

`sdks/python`, package `dottuner`. Python 3.10+. Uses httpx, httpx-sse and platformdirs.

# 1. Public

- `Tuner(options: TunerOptions)`: for normal code. Updates in a background thread.
- `AsyncTuner(options: TunerOptions)`: for asyncio.

| Member | Parameters | Returns |
| --- | --- | --- |
| `start`, `close` | none | `None`. `async` in `AsyncTuner`. Also as `with` and `async with` |
| `get` | `block: str` | `Mapping[str, Any]`, read-only |
| `info` | `block: str` | `BlockInfo` |
| `on_change` | `handler: Callable[[BlockChange], None]` | `Callable[[], None]`, stops it |

| Dataclass (frozen) | Fields |
| --- | --- |
| `BlockInfo` | `version: str`, `shadow_id: UUID \| None`, `is_stale: bool` |
| `BlockChange` | `block: str`, `old: BlockInfo \| None`, `new: BlockInfo` |

- `TunerOptions` has the same options as [.NET](dotnet-signatures.md), in snake_case.

# 2. Modules

`_http.py`, `_live.py`, `_poller.py`, `_update_loop.py`, `_disk_cache.py`, `_options.py`

- Put the decisions (ignore, fetch, back off) in one module without I/O. The two clients then share them.
- The background thread should be a daemon. After a fork, should start again in the child, since many Python servers fork.

# 3. Optional: `dottuner[pydantic]`

- `TunerSettingsSource`, a source for pydantic-settings.

# 4. Tests

- pytest on 3.10 to 3.13, mypy, Ruff, plus the [conformance runner](conformance.md) for both clients

