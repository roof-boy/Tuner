# Dashboard app

`src/Dashboard/Tuner.Dashboard`. Blazor WebAssembly with Fluent UI Blazor v5.

| File | Builds | Milestone |
| --- | --- | --- |
| [shell](shell.md) | Layout, API client, sign-in | M4 |
| [projects-and-environments](projects-and-environments.md) | Navigation and settings | M4 |
| [block-editor](block-editor.md) | The generated form | M4 |
| [history-and-diff](history-and-diff.md) | Undo, redo, restore, compare | M4 |
| [schema-builder](schema-builder.md) | Schemas and migrations | M4 |
| [admin-pages](admin-pages.md) | Users, tokens, audit, webhooks, OIDC | M4, M8 |
| [review-queue](review-queue.md) | Change requests | M5 |
| [shadow-pages](shadow-pages.md) | Shadow configs | M6 |
| [source-pages](source-pages.md) | Dynamic sources | M7 |

## Rules for every page

- Talk to the server only through the generated client. Never reference a server project, except `Tuner.Schemas.Rules`.
- Hide what the user may not do, but expect the server to refuse it too.
- Show field errors at the field, everything else in a `FluentMessageBar`.
- On 409, offer to reload. Don't throw away what the person typed.

