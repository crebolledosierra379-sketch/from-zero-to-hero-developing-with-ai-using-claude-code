# OrderManager.API

ASP.NET Core (.NET 10) Web API used as the main demo project from **Section 4** onward in the Claude Code course. It manages customers' orders: list (paged), fetch, and create, with optional discount codes.

> **Deployment blocker: there is no authentication or authorization.** Every endpoint is anonymous. See [Security status](#security-status). Do not expose this API beyond localhost until that is resolved.

## Stack

- ASP.NET Core Web API (controllers), `net10.0`
- Entity Framework Core 10.0.10 + SQLite
- xUnit 2.9.3 (`dotnet test`, VSTest)

## Repository layout

Commands in this README run from the solution folder, `section-05/start/OrderManager.API/` (the one containing `OrderManager.slnx`). The projects are one level down:

```
OrderManager.API/                  <- solution folder (OrderManager.slnx, README, BACKLOG, CLAUDE.md)
  OrderManager.API/                <- web project
    Controllers/    Orders, Customers, Products
    Services/       OrderService, OrderValidationException, GlobalExceptionHandler, PagingRules
    Repositories/   Order, Product, Customer, DiscountCode
    Entities/       Customer, Product, Order, OrderLine, DiscountCode
    Data/           OrderManagerDbContext (model + seed data)
    Dtos/           OrderDtos.cs (CreateOrderDto, OrderDto, OrderLineDto, PagedResult<T>)
  OrderManager.API.Tests/          <- xUnit tests
```

## Architecture

```
Controllers -> IOrderService -> I*Repository -> OrderManagerDbContext -> SQLite
```

- **Controllers** own HTTP concerns: routing, status codes, `ProblemDetails`, request-shape guards. `OrdersController` and `CustomersController` depend on `IOrderService` only.
- **`OrderService`** owns orchestration, business rules and the entity-to-DTO mapping (`private static Map`). Services return `null` for not-found; controllers translate that to `404`.
- **Repositories** own EF queries and `Include`s. Order reads share one `OrdersWithDetails()` query (`Customer`, `Lines`, `Lines.Product`). There is no lazy loading.
- **`GlobalExceptionHandler`** is the single place exceptions become responses (see [Error handling](#error-handling)).
- All repositories, the service and the `DbContext` are `AddScoped` (one per request).

Known exception to the layering: `ProductsController` injects `IProductRepository` and returns the `Product` entity directly.

## Build, test, audit, run

All from the solution folder:

```powershell
dotnet build OrderManager.slnx                                           # the solution uses the .slnx format
dotnet test                                                              # all tests (42 at the time of writing)
dotnet test --filter "FullyQualifiedName~CreateAsync_WithEmptyLines"     # one test
dotnet list OrderManager.slnx package --vulnerable --include-transitive  # NuGet vulnerability audit
dotnet run --project OrderManager.API                                    # start the API
```

- `dotnet run` uses the first launch profile in `Properties/launchSettings.json`: `http://localhost:5070`, environment `Development`. The `https` profile (`--launch-profile https`) listens on `https://localhost:7121` and `http://localhost:5070`.
- The audit currently reports no vulnerable packages. Two transitive High advisories (`Microsoft.OpenApi` 2.0.0, `SQLitePCLRaw.lib.e_sqlite3` 2.1.11) are overridden by direct references to `Microsoft.OpenApi` 2.7.5 and `SQLitePCLRaw.lib.e_sqlite3` 3.53.3 in `OrderManager.API.csproj`; remove them once the parent packages ship patched dependencies.
- Only the test classes that use SQLite (`OrderServiceQueryCountTests`) exercise the native SQLite library; the rest use the EF in-memory provider.

## Endpoints

Base path `/api`. Errors use RFC 7807 `ProblemDetails` with a `traceId` extension.

| Method and path | Success | Errors |
|---|---|---|
| `GET /api/orders?page=1&pageSize=20` | `200` `PagedResult<OrderDto>` (`items`, `page`, `pageSize`, `totalCount`), newest first. `page` >= 1, `pageSize` 1-100. | `400` for out-of-range paging |
| `GET /api/orders/{id}` | `200` `OrderDto` | `404` unknown id |
| `POST /api/orders` | `201` `OrderDto` with a `Location` header pointing at `GET /api/orders/{id}` | `400` (below) |
| `GET /api/customers/{customerId}/orders` | `200` `List<OrderDto>`, newest first; `200 []` when the customer has no orders | `404` unknown customer |
| `GET /api/products` | `200` list of products (`id`, `name`, `unitPrice`, `stockQuantity`) | |
| `GET /api/products/{id}` | `200` product | `404` unknown id |
| `GET /openapi/v1.json` | OpenAPI document, **Development environment only** | |

`POST /api/orders` body:

```json
{ "customerId": 1, "lines": [ { "productId": 1, "quantity": 2 } ], "discountCode": "SAVE10" }
```

`discountCode` is optional; it is trimmed and upper-cased before lookup. `OrderDto` carries `id`, `customerId`, `customerName`, `createdAt`, `lines`, `subtotal`, `appliedDiscountCode`, `discountPercentage` and `total`. `total = subtotal - round(subtotal * discountPercentage / 100, 2)`. The discount percentage is snapshotted onto the order when it is created.

`POST /api/orders` returns `400` for: empty or missing `Lines`; any line with `Quantity <= 0`; unknown customer; unknown product; unknown, inactive or expired discount code; and malformed JSON or wrong types (a framework `ValidationProblemDetails` with an `errors` dictionary, unlike the plain `ProblemDetails` of the explicit checks).

**Known bug (B-2, open):** `OrderService.CreateAsync` does not copy `Product.UnitPrice` to `OrderLine.UnitPrice`, so created orders report `unitPrice`, `lineTotal`, `subtotal` and `total` as `0`. A `// BUG:` comment marks the spot.

## Seed data

`EnsureCreated()` creates the schema and applies `HasData` seeds from `OrderManagerDbContext`:

| Customers | |
|---|---|
| 1 | Acme Corp, orders@acme.test |
| 2 | Globex, purchasing@globex.test |

| Products | Unit price | Stock |
|---|---|---|
| 1 Widget | 9.99 | 100 |
| 2 Gadget | 19.99 | 50 |
| 3 Gizmo | 29.99 | 25 |

| Discount code | Percentage | State |
|---|---|---|
| `SAVE10` | 10 | active |
| `SAVE20` | 20 | active |
| `PAUSED30` | 30 | inactive |
| `EXPIRED50` | 50 | active, expired 2020-01-01 UTC |

**Known defect: on a fresh SQLite database only `SAVE10` is actually persisted.** The `CK_DiscountCodes_Percentage` check constraint (`Percentage >= 0 AND Percentage <= 100`) runs against a `decimal` that SQLite stores as TEXT, so the comparison is lexicographic and rejects `'20.0'`, `'30.0'` and `'50.0'`. Observed on a freshly created database: the `DiscountCodes` table held only `SAVE10`, and startup raised no error. As a result `SAVE20`, `PAUSED30` and `EXPIRED50` answer "The discount code does not exist." against a real database, while the in-memory unit tests (which insert their own rows) do not see the problem.

## Local database

- `appsettings.json` sets `ConnectionStrings:OrderManager` to `Data Source=ordermanager.db`, a relative path. Under `dotnet run --project OrderManager.API` the file is created in the web project folder (`OrderManager.API/OrderManager.API/ordermanager.db`). It is git-ignored (`*.db`).
- `Program.cs` calls `Database.EnsureCreated()` at startup. It creates the schema and seed data only when the database does not exist; **it does nothing to an existing `.db` file**. After changing entities, columns, indexes or seed data, stop the app and delete `ordermanager.db` so it is recreated. There are no migrations.
- Override the location without editing files with the environment variable `ConnectionStrings__OrderManager`.

## Error handling

- `OrderValidationException` (sealed) is the one exception for caller-correctable order failures: empty lines, non-positive quantity, unknown customer or product, unknown/inactive/expired discount code. Its messages are written for the client and are returned verbatim.
- `GlobalExceptionHandler` (an `IExceptionHandler`, registered with `AddProblemDetails` and `UseExceptionHandler()` in `Program.cs`) turns it into `400` with the message as `detail`. Every other exception becomes `500` with the fixed `detail` "An unexpected error occurred."; the real exception is logged server-side and its message is never sent to the client. A request the client aborted writes no response.
- A stored discount percentage outside 0-100 is treated as corrupt data, not a caller mistake: it throws `InvalidOperationException` and returns `500`.
- Controllers keep request-shape guards (empty lines, non-positive quantity, paging) that return `400` before the service runs; the service re-checks the same rules so non-HTTP callers cannot bypass them. The messages are shared constants.
- The `400` and `404` paths were exercised against a running instance. The `500` path is covered by `GlobalExceptionHandlerTests` (it asserts the generic message and that the exception text is absent) but was not triggered over HTTP.

## Security status

- **No authentication or authorization.** `Program.cs` calls `UseAuthorization()` but registers no authentication scheme, and no controller has `[Authorize]`. Anyone who can reach the port can create orders and read any order or any customer's orders by id (including customer names). **This is a production blocker.**
- Other hardening gaps to close before deployment: `AllowedHosts` is `*`; no HSTS and no rate limiting; no limits on lines per order or on quantity; `GET /api/customers/{id}/orders` is not paged.
- No secrets are committed; the connection string is a local file path.

## Tests

`OrderManager.API.Tests`: `OrderServiceTests` (in-memory provider), `OrderServiceQueryCountTests` (SQLite, asserts query counts), `OrdersControllerTests`, `CustomersControllerTests`, `GlobalExceptionHandlerTests`. Conventions are in `.claude/rules/tests.md` and `.claude/rules/controllers.md`.

## Backlog

This project ships with seeded bugs and smells on purpose. See [`BACKLOG.md`](./BACKLOG.md). Fix only the item you were asked to fix and leave other `// BUG:` / `// NOTE:` comments alone.
