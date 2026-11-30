# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this repo is

Teaching material for a Claude Code course. `BACKLOG.md` lists bugs and smells that are **seeded on purpose** — they are the exercises.

**Fix only the backlog item you were asked to fix. Leave every other item, and its `// BUG:` / `// NOTE:` comment, exactly as it is** — including when you are editing the same file or the same method. All items in `BACKLOG.md` (B-1, B-2, F-1, F-2, S-1, S-2, plus exception-handling and dependency-advisory hardening) are currently completed — see that file for what each covered. The one open, deliberately-tracked gap is **authentication**: there is no `AddAuthentication`/`AddAuthorization`/`[Authorize]` anywhere, so every endpoint is anonymous. That's a production blocker, not something to fix incidentally while touching other code.

## Commands

```powershell
dotnet build OrderManager.slnx                                          # solution uses the .slnx format
dotnet test                                                             # all tests
dotnet test --filter "FullyQualifiedName~CreateAsync_WithEmptyLines"    # one test
dotnet run --project OrderManager.API                                   # OpenAPI at /openapi/v1.json in Development
dotnet list OrderManager.slnx package --vulnerable --include-transitive # package audit
```

The audit currently reports no vulnerable packages. It used to report two transitive High advisories (`Microsoft.OpenApi` 2.0.0, `SQLitePCLRaw.lib.e_sqlite3` 2.1.11); both are now pinned above their vulnerable floor by direct `PackageReference` overrides in `OrderManager.API.csproj` (`Microsoft.OpenApi` 2.7.5, `SQLitePCLRaw.lib.e_sqlite3` 3.53.3 — see the comment there). If the audit starts reporting either again, check whether the parent package (`Microsoft.AspNetCore.OpenApi` / `Microsoft.EntityFrameworkCore.Sqlite`) has since bumped its own floor past these pins, and remove the override if so.

## Layer boundaries

```
Controllers → IOrderService → I*Repository → OrderManagerDbContext → SQLite
```

| Layer | Owns | Never does |
|---|---|---|
| **Controllers** `OrderManager.API/Controllers` | HTTP: routing, status codes, `ProblemDetails`, request-shape guards | Touch `DbContext` or entities; catch exceptions themselves (see Exception handling below) |
| **Exception handling** `OrderManager.API/ExceptionHandling/GlobalExceptionHandler.cs` | Centralized RFC 7807 translation for every unhandled exception | — |
| **Services** `Services/OrderService.cs` | Orchestration, business rules, validation via `OrderValidationException` | Return entities; map to DTOs |
| **Mapping** `Services/OrderMapper.cs` | The only entity→DTO translation, via `internal static OrderMapper.Map` | Validate or orchestrate |
| **Repositories** `Repositories/` | EF queries, `Include` strategy, `SaveChangesAsync` | Map to DTOs or validate |
| **Entities** `Entities/` | EF-mapped classes with navigation properties | Cross the HTTP boundary |
| **DTOs** `Dtos/OrderDtos.cs` | Positional records on the wire | Carry behaviour |
| **Tests** `OrderManager.API.Tests` | See `.claude/rules/tests.md` | |

Controller conventions: `.claude/rules/controllers.md`.

## Constraints

**No lazy loading.** No proxies are configured, so a navigation property the query didn't `Include` stays `null`/empty and is *never* fetched on access. `OrderRepository` centralizes the `Include` chain (`Customer`, `Lines`, `Lines.Product`) in a private `OrdersWithDetails()` query used by every read method, including `GetAllAsync` — which is why `OrderMapper.Map` still guards with `l.Product?.Name ?? string.Empty` rather than assuming those navigations are populated by construction.

EF *relationship fixup* wires up navigations for entities already tracked by the same context, so a test can show populated navigations that a real request would leave empty. A green test does not prove your `Include`s are correct.

**One `DbContext` per request.** All three repositories are `AddScoped` alongside the context, so `IOrderRepository.SaveChangesAsync()` commits everything tracked in that request — not just orders.

**Not-found signalling.** Services return `null`; controllers translate to `NotFound()`. `GetByCustomerIdAsync` returns `null` when the *customer* doesn't exist (404) and an empty list when the customer exists with no orders (`200 []`). Preserve that distinction.

**Validate twice, deliberately.** For request-shape checks the controller can make cheaply (e.g. empty `Lines`), it returns 400 + `ProblemDetails` before calling the service; the service independently throws so non-HTTP callers can't bypass the invariant. Existence checks (customer, product, discount code) can only be enforced service-side — they need a repository lookup a controller can't duplicate without reaching past `IOrderService`.

**`OrderValidationException` is the one exception type for every caller-correctable failure in `CreateAsync`** — empty lines, non-positive quantity, unknown customer/product, unknown/inactive/expired discount code. `GlobalExceptionHandler` maps it to 400 with its own `Message`; every other exception becomes a generic 500 with no message/stack disclosure. Controllers don't `catch` anything themselves anymore — don't add a local `try/catch` back into a controller action.

**`EnsureCreated()`, not migrations.** `Program.cs` calls it, and it no-ops when `ordermanager.db` already exists — new entities, columns, or indexes will not appear. Delete the `.db` file after a model change, or move the project to `dotnet ef migrations`. Note `OrderManager.API/ordermanager.db` is currently committed to git — running the app locally can write to that tracked file, so check `git status` before committing after a local run.

**`IOrderService` has three implementations.** Adding a member breaks the stubs in `OrdersControllerTests` and `CustomersControllerTests`; expect to update both.

## Git

`bin/` and `obj/` are in `.gitignore`, but ~315 build artifacts were committed before it was added and remain tracked. Every build or test run dirties them, so `git status` and `git diff` are noisy — stage source files explicitly rather than using `git add -A`.
