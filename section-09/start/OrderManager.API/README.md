# OrderManager.API

ASP.NET Core (.NET 10) Web API for managing orders, backed by EF Core + SQLite. Used as the running demo project for the Claude Code course from Section 4 onward.

## Stack

- ASP.NET Core Web API (controllers), .NET 10
- Entity Framework Core 10 + SQLite (`Microsoft.EntityFrameworkCore.Sqlite`)
- xUnit 2.9.3 (VSTest) — EF Core InMemory for most service tests, a real SQLite provider + `DbCommandInterceptor` for tests that verify round-trip counts

## Architecture

```
Controllers → IOrderService → I*Repository → OrderManagerDbContext → SQLite
```

| Layer | Path | Owns |
|---|---|---|
| Controllers | `OrderManager.API/Controllers/` | HTTP routing, status codes, `ProblemDetails`, request-shape guards |
| Exception handling | `OrderManager.API/ExceptionHandling/GlobalExceptionHandler.cs` | Centralized RFC 7807 translation for every unhandled exception |
| Services | `OrderManager.API/Services/OrderService.cs` | Orchestration, business rules, validation |
| Mapping | `OrderManager.API/Services/OrderMapper.cs` | The only entity→DTO translation (`internal static OrderMapper.Map`) |
| Repositories | `OrderManager.API/Repositories/` | EF queries, `Include` strategy, `SaveChangesAsync` |
| Entities | `OrderManager.API/Entities/` | EF-mapped classes with navigation properties |
| DTOs | `OrderManager.API/Dtos/OrderDtos.cs` | Positional records on the wire |
| Data | `OrderManager.API/Data/OrderManagerDbContext.cs` | `DbContext`, model config, seed data |

One deviation from this table: `ProductsController` injects `IProductRepository` directly and returns `Product` entities as-is, rather than going through `IOrderService`/a DTO.

## Endpoints

| Method | Route | Body | Returns | Notes |
|---|---|---|---|---|
| GET | `/api/orders?page=&pageSize=` | – | `200 PagedResult<OrderDto>` | `page` defaults to 1, `pageSize` to 20 (max 100); invalid values → `400 ProblemDetails` |
| GET | `/api/orders/{id:int}` | – | `200 OrderDto` / `404` | |
| POST | `/api/orders` | `CreateOrderDto` | `201 OrderDto` | Validation failures → `400 ProblemDetails` (see Exception handling) |
| GET | `/api/customers/{customerId:int}/orders` | – | `200 List<OrderDto>` / `404` | `404` means the *customer* doesn't exist; a customer with no orders returns `200 []` |
| GET | `/api/products` | – | `200 List<Product>` | Returns entities directly, not DTOs (see note above) |
| GET | `/api/products/{id:int}` | – | `200 Product` / `404` | |

`CreateOrderDto`: `{ customerId: int, lines: [{ productId: int, quantity: int }], discountCode?: string }`.

## Seeded data

Seeded via `OrderManagerDbContext.OnModelCreating` (`HasData`), applied when `EnsureCreated()` builds the database from scratch — see **Local database** below.

**Customers**

| Id | Name | Email |
|---|---|---|
| 1 | Acme Corp | orders@acme.test |
| 2 | Globex | purchasing@globex.test |

**Products**

| Id | Name | UnitPrice | StockQuantity |
|---|---|---|---|
| 1 | Widget | 9.99 | 100 |
| 2 | Gadget | 19.99 | 50 |
| 3 | Gizmo | 29.99 | 25 |

**Discount codes**

| Id | Code | Percentage | Active | Expires |
|---|---|---|---|---|
| 1 | SAVE10 | 10% | yes | never |
| 2 | SAVE20 | 20% | yes | never |
| 3 | PAUSED30 | 30% | **no** | never |
| 4 | EXPIRED50 | 50% | yes | 2020-01-01 (expired) |

## Local database

`Program.cs` calls `db.Database.EnsureCreated()` on startup — it creates `ordermanager.db` (SQLite) if the file doesn't exist, applying the current model and the seed data above. **It does not apply migrations and does not update an existing database**: if you change an entity, add a property, or add seed data, the running app won't see it until you delete `ordermanager.db` (and any `-shm`/`-wal` files next to it) and restart, or the project moves to `dotnet ef migrations`.

`OrderManager.API/ordermanager.db` is currently committed to the repository. Running the app locally can write to that tracked file (e.g. via `POST /api/orders`), so check `git status` before committing if you've run the app.

## Exception handling

Every unhandled exception is caught centrally by `GlobalExceptionHandler` (`OrderManager.API/ExceptionHandling/GlobalExceptionHandler.cs`), registered via `AddExceptionHandler<GlobalExceptionHandler>()` + `AddProblemDetails()` + `app.UseExceptionHandler()` in `Program.cs`:

- `OrderValidationException` → `400` with `Exception.Message` — the single type used for every caller-correctable failure in `OrderService.CreateAsync`: empty lines, non-positive quantity, unknown customer/product, unknown/inactive/expired discount code.
- `ArgumentOutOfRangeException` → `400` with `Exception.Message` — the paging-guard backstop for non-HTTP callers.
- Everything else → `500` with a fixed `"An unexpected error occurred."` — no exception message, type name, or stack trace is ever returned to the caller.

Every response, success or error, is logged server-side with the real exception attached.

## Commands

```powershell
dotnet build OrderManager.slnx                                          # solution uses the .slnx format
dotnet test                                                             # all tests
dotnet test --filter "FullyQualifiedName~CreateAsync_WithEmptyLines"    # one test
dotnet run --project OrderManager.API                                   # OpenAPI at /openapi/v1.json in Development
dotnet list OrderManager.slnx package --vulnerable --include-transitive # package audit — currently reports no vulnerable packages
```

## ⚠️ Not production-ready: no authentication

There is no authentication or authorization anywhere in this API — no `AddAuthentication`, no `AddAuthorization`, no `[Authorize]` on any controller or action. Every endpoint above is fully anonymous, including order creation, and IDs are sequential integers with no ownership check (e.g. `GET /api/customers/{customerId}/orders` returns any customer's order history for any `customerId` supplied). **This must be addressed before any real deployment.** It's the one deliberate, tracked gap in an otherwise-complete backlog — see `BACKLOG.md`.

## Known issues

Remaining and resolved backlog items are tracked in [`BACKLOG.md`](./BACKLOG.md).
