# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this repo is

Teaching material for a Claude Code course. `BACKLOG.md` lists bugs and smells that are **seeded on purpose** — they are the exercises.

**Fix only the backlog item you were asked to fix. Leave every other item, and its `// BUG:` / `// NOTE:` comment, exactly as it is** — including when you are editing the same file or the same method. Currently live:

- **B-2** — `OrderService.CreateAsync` never copies `Product.UnitPrice` to `OrderLine.UnitPrice`, so every `OrderDto.Total` computes to `0`.
- **S-1** — `OrderService` deliberately mixes validation, mapping, logging, and orchestration.

Open gaps, not exercises: **no authentication/authorization** (production blocker, see `README.md`), and the seeded discount codes `SAVE20`, `PAUSED30`, `EXPIRED50` don't persist on SQLite (see Constraints).

## Folder layout

This file lives in the solution folder `section-05/start/OrderManager.API/`. The projects are one level down: `OrderManager.API/OrderManager.API/` (web) and `OrderManager.API/OrderManager.API.Tests/`. Paths below like `Controllers/` or `Services/` are inside the web project. Run commands from the solution folder.

## Commands

```powershell
dotnet build OrderManager.slnx                                          # solution uses the .slnx format
dotnet test                                                             # all tests
dotnet test --filter "FullyQualifiedName~CreateAsync_WithEmptyLines"    # one test
dotnet run --project OrderManager.API                                   # OpenAPI at /openapi/v1.json in Development
dotnet list OrderManager.slnx package --vulnerable --include-transitive # package audit
```

The audit is expected to report **no** vulnerable packages. `Microsoft.OpenApi` and `SQLitePCLRaw.lib.e_sqlite3` are pinned as direct references in `OrderManager.API.csproj` to override vulnerable transitive versions; keep them unless the parent packages ship patched dependencies. A new `NU1903` warning or audit finding is a regression.

## Layer boundaries

```
Controllers → IOrderService → I*Repository → OrderManagerDbContext → SQLite
```

| Layer | Owns | Never does |
|---|---|---|
| **Controllers** `Controllers/` | HTTP: routing, status codes, `ProblemDetails`, request-shape guards | Touch `DbContext` or entities |
| **Services** `Services/OrderService.cs` | Orchestration, business rules, entity→DTO mapping via `private static Map` | Return entities |
| **Repositories** `Repositories/` | EF queries, `Include` strategy, `SaveChangesAsync` | Map to DTOs or validate |
| **Entities** `Entities/` | EF-mapped classes with navigation properties | Cross the HTTP boundary |
| **DTOs** `Dtos/OrderDtos.cs` | Positional records on the wire | Carry behaviour |
| **Tests** `OrderManager.API.Tests` | See `.claude/rules/tests.md` | |

`ProductsController` is a known violation (injects `IProductRepository`, returns the `Product` entity); don't copy it. Controller conventions: `.claude/rules/controllers.md`.

## Exception handling

`Services/GlobalExceptionHandler.cs` (`IExceptionHandler`, wired in `Program.cs`) is the **only** place exceptions become responses. Controllers don't `try/catch` for HTTP translation.

**Validation-exception rule:** throw `OrderValidationException` for — and only for — failures the caller can correct (bad request shape, unknown customer/product/discount code). It maps to **400** with its message as `detail`, so a message must be client-safe: use the constants and `CustomerNotFound`/`ProductNotFound` factories on the type, never interpolate other data. Anything else (corrupt data, a failed reload, DB errors) must throw another exception type: it becomes **500** with the fixed detail "An unexpected error occurred." and is logged, never echoed. Don't catch-and-rethrow to change that.

## Constraints

**No lazy loading.** No proxies are configured, so a navigation property the query didn't `Include` stays `null`/empty and is *never* fetched on access. `OrderRepository` defines the includes once in `OrdersWithDetails()` (`Customer`, `Lines`, `Lines.Product`) and every order read goes through it; `Map` still guards with `l.Product?.Name ?? string.Empty`.

EF *relationship fixup* wires up navigations for entities already tracked by the same context, so a test can show populated navigations that a real request would leave empty. A green test does not prove your `Include`s are correct.

**One `DbContext` per request.** All repositories (order, product, customer, discount code) are `AddScoped` alongside the context, so `IOrderRepository.SaveChangesAsync()` commits everything tracked in that request — not just orders.

**Not-found signalling.** Services return `null`; controllers translate to `NotFound()`. `GetByCustomerIdAsync` returns `null` when the *customer* doesn't exist (404) and an empty list when the customer exists with no orders (`200 []`). Preserve that distinction. (An unknown customer/product *inside a `POST /api/orders` body* is different: it's an `OrderValidationException` → 400.)

**Validate twice, deliberately.** The controller returns 400 + `ProblemDetails`, and the service independently throws `OrderValidationException` so non-HTTP callers can't bypass the invariant. Share the message constant across both layers rather than duplicating the literal.

**`EnsureCreated()`, not migrations.** `Program.cs` calls it, and it no-ops when `ordermanager.db` already exists — new entities, columns, indexes or seed data will not appear. The connection string `Data Source=ordermanager.db` is relative; under `dotnet run --project` the file lands in the web project folder (`OrderManager.API/OrderManager.API/ordermanager.db`, git-ignored). Delete it after a model change, or move the project to `dotnet ef migrations`. Override with env var `ConnectionStrings__OrderManager` to test against a throwaway file.

**SQLite stores `decimal` as TEXT.** The `CK_DiscountCodes_Percentage` check therefore compares lexicographically and silently drops the seeded `SAVE20`, `PAUSED30` and `EXPIRED50` rows on a fresh database (only `SAVE10` persists). The in-memory provider doesn't enforce it, so tests don't notice. Don't write new SQLite constraints or comparisons on `decimal` columns without testing against SQLite.

**`IOrderService` has three implementations.** Adding a member breaks the stubs in `OrdersControllerTests` and `CustomersControllerTests`; expect to update both.

## Git

`bin/` and `obj/` are git-ignored and none are tracked, so builds don't dirty `git status`. `*.db` (including `-shm`/`-wal`) is ignored too. Still stage source files explicitly rather than using `git add -A`: the repo root is several levels up and also holds other course sections.
