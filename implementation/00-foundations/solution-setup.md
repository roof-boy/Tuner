# Solution setup

# 1. Create the root files

| File | Holds |
| --- | --- |
| `global.json` | .NET 10 SDK pin |
| `Directory.Build.props` | nullable on, warnings as errors, analyzers at `latest-recommended` |
| `Directory.Packages.props` | central package versions |
| `Tuner.slnx` | the solution |
| `LICENSE` | Apache-2.0 |

# 2. Create the shared projects

| Project | Folder | References |
| --- | --- | --- |
| `Tuner.SharedKernel` | `src/BuildingBlocks` | nothing |
| `Tuner.Application.Common` | `src/BuildingBlocks` | SharedKernel |
| `Tuner.Infrastructure` | `src/BuildingBlocks` | Application.Common |
| `Tuner.ServiceDefaults` | `src/Hosting` | nothing |
| `Tuner.AppHost` | `src/Hosting` | Api |
| `Tuner.Api` | `src/Api` | all of the above except AppHost |

# 3. Create modules as you reach them

- Three projects per module: `Tuner.Modules.X.Core`, `.Application`, `.Infrastructure`, plus `tests/Modules/Tuner.Modules.X.Tests`.
- Add `InternalsVisibleTo` for the module's own layers and its test project.
- Don't create empty module projects ahead of time. Each module's milestone adds its own.

# 4. Set up the AppHost

- Should start PostgreSQL, Valkey and `Tuner.Api`, with a development master key.
- Should be the only thing a developer has to run.

