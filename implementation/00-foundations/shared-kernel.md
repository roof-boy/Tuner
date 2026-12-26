# Shared kernel

Exact signatures: [shared-kernel-signatures](shared-kernel-signatures.md).

Project `Tuner.SharedKernel`. No package references at all.

# 1. Result and Error

| Type | Exposes |
| --- | --- |
| `Result` | `IsSuccess`, `IsFailure`, `Error`, `Success()`, `Failure(error)` |
| `Result<T>` | the same plus `Value`; converts implicitly from `T` and from `Error` |
| `Error` | `Kind`, `Code`, `Message`, optional `FieldErrors` |
| `ErrorKind` | `ValidationFailed`, `Conflict`, `Forbidden`, `NotFound`, `Unauthorized`, `Unavailable` |
| `FieldError` | `Path`, `Code`, `Message` |

- Reading `Value` on a failure should throw. That is a bug, not a flow.
- `Code` is stable and dotted, such as `config.block_not_found`. Clients may depend on it.

# 2. Entities

| Type | Exposes |
| --- | --- |
| `Entity` | `Id`, equality by id |
| `AggregateRoot` | `DomainEvents`, protected `Raise(event)`, `ClearDomainEvents()` |
| `IDomainEvent` | marker, with `OccurredAt` |
| `ActorRef`, `ActorKind`, `ProjectRole` | shared by several modules |

- Aggregates receive the current time as an argument. Core never reads a clock.

# 3. Tests

- Implicit conversions, and throwing on `Value` of a failure

