# Delivery storage and cache

Exact signatures: [internals](internals.md).

# 1. ISnapshotCache (port)

| Method | Key | Holds |
| --- | --- | --- |
| `GetEnvironmentAsync` | `env:{project}/{env}` | ids for the two keys |
| `GetIndexAsync` | `index:{environmentId}` | block index and running shadows |
| `GetSnapshotAsync` | `snap:{environmentId}:{blockId}:{version}` | merged static values |
| `EvictEnvironmentAsync` | tag of the environment | |

- Each takes a delegate that loads the value when missing.
- Built on `HybridCache`: in process, then Valkey.
- Lifetimes: 5 minutes for environment and index, 1 hour for snapshots.
- Snapshots hold secret **references**. Plain secrets must never enter the cache.
- When Valkey is down, should carry on with the in-process cache and the database.

# 2. Tables

- `delivery.instances`: environment, instance id, token id, SDK, first and last seen, connected, last version per block
- `IInstanceRepository`: `UpsertManyAsync`, `ListAsync`, `TrimAsync`

