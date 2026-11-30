---
name: api-conventions
description: OrderManager.API architecture, HTTP error, data access and xUnit test conventions. Use when writing or changing controllers, services, repositories, DTOs, or tests in this repo.
user-invocable: false
paths:
  - "OrderManager.API/**/*.cs"
  - "OrderManager.API.Tests/**/*.cs"
---

# OrderManager.API conventions

Background knowledge, not a task. Apply it while editing C# in `OrderManager.API` and
`OrderManager.API.Tests`. `CLAUDE.md`, `.claude/rules/controllers.md` and
`.claude/rules/tests.md` are the source of truth; if they disagree with this file, they win.

**Seeded backlog items:** `// BUG:` / `// NOTE:` comments mark deliberate exercises listed in
`BACKLOG.md`. Fix only what was asked; leave every other item and its comment untouched, even in
the same file or method. Missing authentication is a known open gap — don't add it incidentally.

## Architecture

```
Controllers → IOrderService → I*Repository → OrderManagerDbContext → SQLite
```

| Layer | Owns | Never does |
|---|---|---|
| Controllers | Routing, status codes, `ProblemDetails`, request-shape guards | Touch `DbContext`/entities, `try/catch` |
| `GlobalExceptionHandler` | RFC 7807 translation of unhandled exceptions | — |
| Services | Orchestration, business rules, `OrderValidationException` | Return entities, map to DTOs |
| `OrderMapper` | The only entity→DTO mapping (`internal static OrderMapper.Map`) | Validate, orchestrate |
| Repositories | EF queries, `Include` strategy, `SaveChangesAsync` | Map, validate |
| Entities | EF-mapped classes | Cross the HTTP boundary |
| DTOs (`Dtos/OrderDtos.cs`) | Positional records | Carry behaviour |

- `EnsureCreated()` is used, not migrations. Model changes need the `.db` file deleted.
- One scoped `DbContext` per request; `IOrderRepository.SaveChangesAsync()` commits everything tracked.
- `IOrderService` has three implementations (`OrderService`, `RecordingOrderService`,
  `StubOrderService`). Adding a member means updating both test stubs in the same change.

## Controllers

- Depend on `IOrderService` only — no `DbContext`, repositories, or `Entities/` types. If data
  isn't reachable through the service, add a service method.
- `[ApiController]` + `[Route("api/[controller]")]`; type-constrained params (`{id:int}`).
  `GET api/customers/{customerId}/orders` lives on `CustomersController`.
- Return `Task<ActionResult<T>>` (never bare `T` or `IActionResult`):
  `Ok(dto)`, `CreatedAtAction(nameof(GetById), new { id = created.Id }, created)`, and
  `NotFound()` when the service returns `null`.
- Controllers don't map and don't `catch`.
- Not-found: service `null` → 404. `GetByCustomerIdAsync` returns `null` for a missing customer
  (404) and an empty list for a customer with no orders (`200 []`). Preserve the distinction.

## HTTP errors (RFC 7807)

- Client errors use `ControllerBase.Problem(detail: ..., statusCode: ...)`, so
  `ProblemDetailsFactory` sets the right `type` and `title`.
  ```csharp
  return Problem(
      detail: PagingRules.InvalidPageMessage,
      statusCode: StatusCodes.Status400BadRequest);
  ```
- Don't hand-roll `ObjectResult` / `BadRequest(new ProblemDetails {...})`, and don't pass `title:`
  unless a domain-specific title is genuinely needed.
- The message goes in `detail:` as a shared constant, also used by the service guard — don't
  duplicate the literal.
- Model-binding failures produce `ValidationProblemDetails` (with `errors`) automatically; explicit
  guards produce plain `ProblemDetails`.
- Unhandled exceptions become a generic 500 via `GlobalExceptionHandler` with no message or stack
  disclosure.

## Validation

- Validate twice, deliberately. Cheap request-shape checks (e.g. empty `Lines`) return 400 from the
  controller *before* the service is called; the service independently throws so non-HTTP callers
  can't bypass the invariant.
- Existence checks (customer, product, discount code) are service-side only.
- `OrderValidationException` is the single exception type for every caller-correctable failure in
  `CreateAsync` (empty lines, non-positive quantity, unknown customer/product, unknown/inactive/
  expired discount code). The handler maps it to 400 with its `Message`.
- Paging bounds live in `PagingRules`; discount logic in `DiscountRules`.

## Data access

- All repository and service I/O is async: `Task`/`Task<T>`, `await`, `ToListAsync`,
  `FirstOrDefaultAsync`, `CountAsync`, `SaveChangesAsync`. No `.Result`/`.Wait()`/sync EF calls.
- No lazy loading. Un-`Include`d navigations stay `null`. `OrderRepository.OrdersWithDetails()`
  centralizes `Customer`, `Lines`, `Lines.Product` for every read; reuse it for new order reads.
- Do paging, filtering and ordering in the query (`OrderByDescending(...).Skip().Take()`), not in
  memory. Ordering by `CreatedAt` should be deterministic.
- `OrderMapper.Map` still guards `l.Product?.Name ?? string.Empty`; keep that defensiveness.
- Services return DTOs, never entities.

## Tests (xUnit 2.9.3)

- `Xunit` is a global using — don't add `using Xunit;`.
- Naming: `Method_Scenario_ExpectedResult`; `With…` for request-shape cases, bare noun for
  not-found. The result segment names everything asserted (`_ThrowsAndPersistsNothing`).
- Service tests: `using var db = CreateDb(); var service = CreateService(db);`. `CreateDb()` seeds
  Customer 1 "Acme", Product 1 "Widget" (10.00, stock 100), Product 2 "Gadget" (25.00, stock 50).
  Add extra rows in the test body; don't change `CreateDb()`.
- Ordering-sensitive tests seed `Order` rows directly with explicit
  `DateTime(..., DateTimeKind.Utc)`, since `CreateAsync` stamps `DateTime.UtcNow`.
- The EF InMemory provider can't verify `Include` correctness, N+1, `Skip`/`Take` in SQL, or SQL
  ordering. Use SQLite in-memory for those (see `OrderServiceSqliteCommandCountTests`).
- Controller tests construct the controller directly with a hand-written `IOrderService` stub (no
  `Mvc.Testing`). Paths that call `Problem()` need a `ProblemDetailsFactory`: copy
  `OrdersControllerTests.CreateController` (`services.AddControllers()` + `DefaultHttpContext`).
- For non-`Ok` results read `result.Result`, not `result.Value`. Assert both
  `objectResult.StatusCode` and `problem.Status`, `problem.Detail` against the shared constant, and
  that the service was not called for controller-guarded rejections.
- Don't assert the `application/problem+json` content type in unit tests.
- Run `dotnet test` (all) or `dotnet test --filter "FullyQualifiedName~Name"`; filter `NU1903`
  noise when scanning output.
