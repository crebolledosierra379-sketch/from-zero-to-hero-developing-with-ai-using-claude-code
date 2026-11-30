---
description: Conventions for ASP.NET Core controllers in OrderManager.API
globs: OrderManager.API/Controllers/**/*.cs
---

# Controller conventions

## Service boundary

Controllers depend on **`IOrderService` only**. Never inject `OrderManagerDbContext`, a repository, or reference a type from `Entities/` — if a controller needs data it can't reach through the service, add a service method rather than reaching past it.

Controllers do not map. `OrderService.Map` is the only entity→DTO translation; a controller receives DTOs already.

Routing follows `[ApiController]` + `[Route("api/[controller]")]`, with type-constrained parameters (`{id:int}`, `{customerId:int}`). `CustomersController` hosts `GET api/customers/{customerId}/orders` because the route belongs to the customer resource, even though it returns orders.

## Typed action results

Return `Task<ActionResult<T>>` — not bare `T`, not `IActionResult`. `T` is the DTO the success path produces (`OrderDto`, `List<OrderDto>`, `PagedResult<OrderDto>`).

- Success with a body → `Ok(dto)`
- Created → `CreatedAtAction(nameof(GetById), new { id = created.Id }, created)`
- Service returned `null` → `NotFound()`

The service's `null` means *not found*; translate it, don't reinterpret it. `GetByCustomerIdAsync` returns `null` for a missing customer (→ 404) and an empty list for a customer with no orders (→ `200 []`).

Because `ActionResult<T>` wraps the result, tests read `result.Result` (not `result.Value`) for non-`Ok` outcomes.

## Problem details

Client errors return RFC 7807 via `ControllerBase.Problem(...)`:

```csharp
return Problem(
    detail: "An order must contain at least one line.",
    statusCode: StatusCodes.Status400BadRequest);
```

- **Use `Problem()`**, not a hand-rolled `ObjectResult`/`BadRequest(new ProblemDetails { ... })` — only `Problem()` goes through `ProblemDetailsFactory` and gets the correct `type` and `title` for the status.
- **Don't pass `title:`** unless a domain-specific title is genuinely needed; the status-derived default (`"Bad Request"`) keeps responses uniform.
- **Put the human-readable message in `detail:`**, as a shared constant — the same string is asserted by the service-layer guard, so don't duplicate the literal.
- Model-binding failures (`?page=abc`, malformed JSON) produce `ValidationProblemDetails` with an `errors` dictionary automatically. Explicit guards produce plain `ProblemDetails` with no `errors`. Don't conflate the two in tests.

## Request-shape guards

Guard request shape in the controller **and** enforce the same invariant in the service (see the empty-`Lines` rule). The controller guard returns 400 before the service is called; the service throw is the backstop for non-HTTP callers.

Reject **before** doing any work, so a rejected request never reaches the service.

## Endpoint tests

Endpoint tests live in `OrderManager.API.Tests` and construct the controller directly with a hand-written `IOrderService` stub — there are no integration tests (`Microsoft.AspNetCore.Mvc.Testing` is not referenced, though `Program.cs` has the `public partial class Program { }` hook).

`ControllerBase.Problem()` resolves `ProblemDetailsFactory` from `HttpContext.RequestServices`, so any test hitting a problem-details path must supply it — copy `OrdersControllerTests.CreateController`, which builds a provider via `services.AddControllers()` and assigns a `DefaultHttpContext`. Tests that only hit `Ok()`/`NotFound()` need no `ControllerContext`.

Assert:

- Both `objectResult.StatusCode` **and** `problem.Status` — they're set independently and can disagree.
- `problem.Detail` exactly, against the shared constant.
- That the service was **not** called for controller-guarded rejections (see `RecordingOrderService.CreateCalled`).

Do **not** assert the `application/problem+json` content type. It's applied by the output formatter at execution time and is not observable on the `ObjectResult` in a unit test.

Naming follows `Action_Scenario_ExpectedResult`, e.g. `Create_WithEmptyLines_Returns400ProblemDetails`, `GetOrders_UnknownCustomer_ReturnsNotFound`.
