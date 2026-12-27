# Shared kernel signatures

# 1. Result

`public class`

| Property | Type |
| --- | --- |
| `IsSuccess` | `bool` |
| `IsFailure` | `bool` |
| `Error` | `Error?` |

| Method | Parameters | Returns |
| --- | --- | --- |
| `Success` *(static)* | none | `Result` |
| `Success<T>` *(static)* | `T value` | `Result<T>` |
| `Failure` *(static)* | `Error error` | `Result` |
| `Failure<T>` *(static)* | `Error error` | `Result<T>` |
| implicit conversion | `Error error` | `Result` |

# 2. `Result<T>`

`public sealed class`, `Result`

| Property | Type |
| --- | --- |
| `Value` | `T` |

| Method | Parameters | Returns |
| --- | --- | --- |
| implicit conversion | `T value` | `Result<T>` |
| implicit conversion | `Error error` | `Result<T>` |

# 3. IDomainEvent

`public interface`

| Property | Type |
| --- | --- |
| `OccurredAt` | `DateTimeOffset` |

# 4. Entity

`public abstract class`

| Property | Type |
| --- | --- |
| `Id` | `Guid` |

| Method | Parameters | Returns |
| --- | --- | --- |
| constructor (protected) | `Guid id` | |
| constructor (protected) | none | |

# 5. AggregateRoot

`public abstract class`, `Entity`

| Property | Type |
| --- | --- |
| `DomainEvents` | `IReadOnlyList<IDomainEvent>` |

| Method | Parameters | Returns |
| --- | --- | --- |
| constructor (protected) | `Guid id` | |
| constructor (protected) | none | |
| `Raise` *(protected)* | `IDomainEvent domainEvent` | `void` |
| `ClearDomainEvents` | none | `void` |

# 6. Records and enums

| Record | Properties |
| --- | --- |
| `Error` | `ErrorKind Kind`, `string Code`, `string Message`, `IReadOnlyList<FieldError>? FieldErrors = null` |
| `FieldError` | `string Path`, `string Code`, `string Message` |

| Enum | Values |
| --- | --- |
| `ErrorKind` | `ValidationFailed`, `Conflict`, `Forbidden`, `NotFound`, `Unauthorized`, `Unavailable` |
| `ActorKind` | `User`, `Token`, `System` |

| Record | Properties |
| --- | --- |
| `ActorRef` | `ActorKind Kind`, `Guid? Id`, `string DisplayName` |

| Enum | Values |
| --- | --- |
| `ProjectRole` | `Viewer = 1`, `Editor = 2`, `Reviewer = 3`, `Admin = 4` |
