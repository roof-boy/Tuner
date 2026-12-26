# ILiveChannel

# 1. Register ILiveChannel

| Method | Takes | Returns |
| --- | --- | --- |
| `StreamAsync` *(read)* | token, instance id, environments, last event id | async stream of SSE items |
| `Broadcast` | `ChangeNotice` | nothing |
| `CloseForToken` | token id | nothing |

# 2. Implement ILiveChannel

Singleton. Calls: `IOutboxReader`, `ITokenAuthenticator`, `ISnapshotCache`

## 2.1 StreamAsync

1. Check that the token covers something in each environment. Otherwise `NotFound`.
2. Register the connection **before** reading the replay, so nothing falls in between.
3. With a last event id: replay from `IOutboxReader.ReadSinceAsync`. On a gap, send one `resync`.
4. Then send live notices, filtered by token scope per block.

- Should send a comment every 15 seconds, and `retry: 5000` at the start.
- Should give each connection a queue of 100. When it is full, drop the queue and send `resync`. A slow client must not slow others.
- Should close when the token expires.
- Should send only `ChangeNotice.ToWire()`.

## 2.2 Broadcast

- Should look up connections by environment id, and never wait for a client.

## 2.3 CloseForToken

- Called when a revocation arrives on the bus.

# 3. Metrics

- `tuner_live_connections`, and `tuner_change_propagation_seconds` from the notice's time to the write.

# 4. Tests

- Reconnect with a last event id misses nothing
- A client never hears about a block outside its scope

