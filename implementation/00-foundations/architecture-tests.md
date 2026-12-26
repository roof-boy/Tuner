# Architecture tests

Project `tests/Tuner.ArchitectureTests`, using NetArchTest.eNhancedEdition.

# 1. Rules

- Core references only `Tuner.SharedKernel`.
- Application references no ASP.NET Core, EF Core or StackExchange.Redis types.
- Infrastructure is referenced only by `Tuner.Api`, for registration.
- A module references other modules' Application only, and only from a lower [row](../conventions.md).
- All Core types are `internal`. In Application, only interfaces, DTOs and the registration class are `public`.
- Every implementation of a module's service interface is `internal sealed`.

# 2. How

- Keep the row list as one table in the test project. A new module that isn't in it should fail the test.
- Discover modules by assembly name, so new ones are covered without edits.
