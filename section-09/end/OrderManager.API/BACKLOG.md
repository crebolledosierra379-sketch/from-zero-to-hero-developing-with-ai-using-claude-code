# OrderManager.API — Backlog

This file lists the known issues and small features that the course works through. Items were seeded in the starter code so we'd have something real for Claude Code to do; all seeded items are now resolved. See `README.md` for the one gap that remains open on purpose.

## Bugs

- **B-1**: `POST /api/orders` does not validate that `Lines` is non-empty. Empty orders get created. **COMPLETED** — guarded in `OrdersController.Create` (400 `ProblemDetails`) and backstopped in `OrderService.CreateAsync` (throws `OrderValidationException`).
- **B-2**: `OrderLine.UnitPrice` is never copied from `Product.UnitPrice` when creating an order, so `OrderDto.Total` is always `0`. **COMPLETED** — `OrderService.CreateAsync` now sets `UnitPrice = product.UnitPrice` on each line.

## Smells

- **S-1**: `OrderService` mixes validation, mapping, logging, and persistence in one class. **COMPLETED** — entity→DTO mapping extracted into `Services/OrderMapper.cs`. Validation, logging, and orchestration remain in `OrderService` by design (see `CLAUDE.md`'s layer table) — that's its defined responsibility now, not leftover mixing.
- **S-2**: `OrderRepository.GetAllAsync()` does not `Include` related data, and `OrderService.GetAllAsync()` re-fetches each order by id (classic N+1). **COMPLETED** — `OrderRepository` centralizes the `Include` chain in a private `OrdersWithDetails()` query used by every read method; the service no longer re-fetches. Proven by `OrderServiceSqliteCommandCountTests` (real SQLite + a `DbCommandInterceptor`): exactly 1 command for `GetAllAsync`, 2 for `GetPagedAsync`.

## Features

- **F-1**: Add a discount code to orders. **COMPLETED**
- **F-2**: Add pagination to `GET /api/orders`. **COMPLETED**

## Hardening

- **H-1**: Centralized exception handling. **COMPLETED** — `OrderValidationException` is now the single type for every caller-correctable failure in `CreateAsync`; `GlobalExceptionHandler` (`ExceptionHandling/`) maps it to 400 and everything else to a generic 500, with no message or stack disclosure. Controllers no longer catch exceptions locally.
- **H-2**: Dependency vulnerability advisories. **COMPLETED** — the two transitive High advisories (`Microsoft.OpenApi` 2.0.0, `SQLitePCLRaw.lib.e_sqlite3` 2.1.11) are pinned above their vulnerable floor by direct `PackageReference` overrides in `OrderManager.API.csproj`. `dotnet list OrderManager.slnx package --vulnerable --include-transitive` currently reports no vulnerable packages.

## Known gaps (not fixed)

- **Authentication/authorization**: there is no `AddAuthentication`, `AddAuthorization`, or `[Authorize]` anywhere in the API — every endpoint, including order creation, is fully anonymous, and sequential integer IDs allow unrestricted enumeration (e.g. any `customerId` on `GET /api/customers/{customerId}/orders`). **This is a production deployment blocker**, tracked here deliberately rather than fixed incidentally while working on something else.
