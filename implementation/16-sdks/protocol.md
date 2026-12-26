# SDK protocol

Write this as `docs/protocol/sdk-conformance.md` in the repository. It stays after 1.0.

# 1. Start

1. Fetch the configured blocks.
2. On failure, load the disk cache.
3. With neither, fail. A setting allows starting empty instead.

- 401 should also fall back to the cache, but be logged as an error.

# 2. Keep up to date

| Strategy | Behaviour |
| --- | --- |
| `live` | SSE. Polls while the stream is down |
| `polling` | every 30 s by default, with `If-None-Match` |
| `startupOnly` | nothing after the start |

- Reconnect after 1 s, doubling to 60 s, with random spread. Send `Last-Event-ID`.
- After every reconnect without a last event id, and on `resync`, fetch everything.

# 3. Handle an event

- Ignore blocks that aren't configured.
- Ignore a version already held, **except** for `shadow_*` kinds. Always ask again for those ([C5](../decisions.md)).
- Fetch with `If-None-Match`. Several events within 100 ms become one fetch.
- Spread the fetch over up to 1 second, so 900 clients don't arrive together.

# 4. Apply

- Replace a block's values as a whole, never half.
- Then call back with block, old and new version, and the shadow flag.
- A callback that throws should be logged and not stop anything.

# 5. Disk cache

- One JSON file per environment. Write to a temporary file, then rename.
- Leave secrets out unless `cacheSecrets` is on. Then only the owner may read the file.

# 6. Every request

- `Authorization`, `Tuner-Instance-Id` (default `{hostname}-{pid}`), `Tuner-Sdk`.
- On 429, wait as long as `Retry-After` says.

