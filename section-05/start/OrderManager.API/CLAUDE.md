# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this repo is

Teaching material for a Claude Code course. `BACKLOG.md` lists bugs and smells that are **seeded on purpose** — they are the exercises.

**Fix only the backlog item you were asked to fix. Leave every other item, and its `// BUG:` / `// NOTE:` comment, exactly as it is** — including when you are editing the same file or the same method. Currently live:

- **B-2** — `OrderService.CreateAsync` never copies `Product.UnitPrice` to `OrderLine.UnitPrice`, so every `OrderDto.Total` computes to `0`.
- **S-1** — `OrderService` deliberately mixes validation, mapping, logging, and orchestration.
- **S-2** — `OrderRepository.GetAllAsync()` has no `Include`s, so `OrderService.GetAllAsync()` re-fetches each order by id (N+1).

Not in the backlog: unknown customer/product in `CreateAsync` throws `InvalidOperationException`, which nothing catches, so those client errors return **500**.

## Commands

```powershell
dotnet build OrderManager.slnx                                          # solution uses the .slnx format
dotnet test                                                             # all tests
dotnet test --filter "FullyQualifiedName~CreateAsync_WithEmptyLines"    # one test
dotnet run --project OrderManager.API                                   # OpenAPI at /openapi/v1.json in Development
dotnet list OrderManager.slnx package --vulnerable --include-transitive # package audit
```

The audit reports two **transitive** High advisories (`Microsoft.OpenApi` 2.0.0, `SQLitePCLRaw.lib.e_sqlite3` 2.1.11). They also surface as `NU1903` warnings on every build and predate any change you make — don't report them as regressions. Being transitive, neither is fixable by bumping a direct `PackageReference` alone.

## Layer boundaries

```
Controllers → IOrderService → I*Repository → OrderManagerDbContext → SQLite
```

| Layer | Owns | Never does |
|---|---|---|
| **Controllers** `OrderManager.API/Controllers` | HTTP: routing, status codes, `ProblemDetails`, request-shape guards | Touch `DbContext` or entities |
| **Services** `Services/OrderService.cs` | Orchestration, business rules, entity→DTO mapping via `private static Map` | Return entities |
| **Repositories** `Repositories/` | EF queries, `Include` strategy, `SaveChangesAsync` | Map to DTOs or validate |
| **Entities** `Entities/` | EF-mapped classes with navigation properties | Cross the HTTP boundary |
| **DTOs** `Dtos/OrderDtos.cs` | Positional records on the wire | Carry behaviour |
| **Tests** `OrderManager.API.Tests` | See `.claude/rules/tests.md` | |

Controller conventions: `.claude/rules/controllers.md`.

## Constraints

**No lazy loading.** No proxies are configured, so a navigation property the query didn't `Include` stays `null`/empty and is *never* fetched on access. This explains most of the codebase: `OrderRepository.GetByIdAsync` and `GetByCustomerIdAsync` include `Customer`, `Lines`, and `Lines.Product`; `GetAllAsync` includes nothing — which is why the service re-fetches each order (S-2), and why `Map` guards with `l.Product?.Name ?? string.Empty`.

EF *relationship fixup* wires up navigations for entities already tracked by the same context, so a test can show populated navigations that a real request would leave empty. A green test does not prove your `Include`s are correct.

**One `DbContext` per request.** All three repositories are `AddScoped` alongside the context, so `IOrderRepository.SaveChangesAsync()` commits everything tracked in that request — not just orders.

**Not-found signalling.** Services return `null`; controllers translate to `NotFound()`. `GetByCustomerIdAsync` returns `null` when the *customer* doesn't exist (404) and an empty list when the customer exists with no orders (`200 []`). Preserve that distinction.

**Validate twice, deliberately.** The controller returns 400 + `ProblemDetails`, and the service independently throws so non-HTTP callers can't bypass the invariant. Share the message string across both layers rather than duplicating the literal.

**`EnsureCreated()`, not migrations.** `Program.cs` calls it, and it no-ops when `ordermanager.db` already exists — new entities, columns, or indexes will not appear. Delete the `.db` file after a model change, or move the project to `dotnet ef migrations`.

**`IOrderService` has three implementations.** Adding a member breaks the stubs in `OrdersControllerTests` and `CustomersControllerTests`; expect to update both.

## Git

`bin/` and `obj/` are in `.gitignore`, but ~315 build artifacts were committed before it was added and remain tracked. Every build or test run dirties them, so `git status` and `git diff` are noisy — stage source files explicitly rather than using `git add -A`.
