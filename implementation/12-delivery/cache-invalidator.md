# CacheInvalidator

Two parts, because an outbox message is handled by one replica but every replica has its own memory.

# 1. CacheInvalidator (outbox consumer, `worker`)

- Consumes every event that carries a `ChangeNotice`.
- Should evict the environment's tag, then publish the notice on `IChangeBus`. Eviction must come first, or clients refetch old data.

# 2. ChangeSubscriber (every `api` replica)

- Subscribes to `IChangeBus` at startup.
- Should evict the environment's tag again in this process. `HybridCache` doesn't clear other servers' memory.
- Then should pass the notice to [`ILiveChannel`](live-channel.md).
- After a lost bus connection, should evict everything and send `resync` to all streams.

# 3. Other events

- `EnvironmentCreated` and `ApprovalPolicyChanged` need no eviction.

# 4. Tests

- Two hosts on one Valkey: publish on one, read the new value on the other

