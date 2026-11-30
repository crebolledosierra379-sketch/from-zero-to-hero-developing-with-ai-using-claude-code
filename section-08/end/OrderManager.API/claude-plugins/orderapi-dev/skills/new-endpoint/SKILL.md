---
name: new-endpoint
description: Scaffold a new OrderManager.API endpoint (controller, service, repository, DTOs, tests) from a short description, following CLAUDE.md conventions.
disable-model-invocation: true
allowed-tools: Read, Grep, Glob, Edit, Write, Bash(dotnet test *), PowerShell(dotnet test *)
---

# New endpoint

Scaffolds a new endpoint end-to-end (controller → service → repository → DTOs → tests)
for the OrderManager.API project, following this repo's layering rules.

## Input

The user invoking `/new-endpoint` supplies a short description of the endpoint they want
(e.g. "GET api/products/{id}/orders — list the orders that contain a given product").
If the description is ambiguous about HTTP verb, route, request/response shape, or
not-found semantics, ask before writing code rather than guessing.

## Before writing anything

1. Read `CLAUDE.md`, `.claude/rules/controllers.md`, and `.claude/rules/tests.md` in full.
   These define the layer boundaries (`Controllers → IOrderService → I*Repository →
   OrderManagerDbContext`), typed `ActionResult<T>` conventions, `Problem()` usage,
   not-found signalling (`null` → 404 vs empty list → `200 []`), and the
   `OrderValidationException` convention — the new endpoint must match them exactly.
2. Find the nearest existing analog for the new endpoint (e.g. a sibling action on
   `OrdersController`/`CustomersController`, a similarly-shaped `IOrderService` method,
   or a comparable repository query) and read it alongside its DTOs and tests. Prefer
   copying an existing pattern over inventing a new one — the same `Include` strategy,
   same `ProblemDetails` helpers, same mapping approach.
3. Note any `// BUG:` / `// NOTE:` comments you pass over while reading. Per CLAUDE.md,
   these mark deliberately-seeded backlog items — leave them untouched; this skill only
   adds a new endpoint.

## Implementation

Work outward from the data layer, matching the style of the nearest analog found above:

1. **DTOs** (`Dtos/OrderDtos.cs` or sibling file) — positional records only, no behaviour.
2. **Repository** (`Repositories/`) — EF query plus whatever `Include` chain the read
   path needs; no mapping, no validation here.
3. **Mapping** — extend `OrderMapper` only if an existing mapper covers this entity;
   it remains the only entity→DTO translation point.
4. **Service** (`Services/OrderService.cs` + `IOrderService`) — orchestration and any
   caller-correctable validation via `OrderValidationException`. Adding a member to
   `IOrderService` breaks `RecordingOrderService` (`OrdersControllerTests`) and
   `StubOrderService` (`CustomersControllerTests`) — update both stubs in the same change.
5. **Controller** — `Task<ActionResult<T>>`, `[ApiController]` routing with type-constrained
   route params, request-shape guards returning `Problem()` *before* calling the service,
   no local `try/catch`, no DbContext/repository/entity references.

## Tests

Add focused xUnit tests per `.claude/rules/tests.md`:

- Service-layer tests in the `OrderServiceTests` style, using `CreateDb()`/`CreateService(db)`.
- Controller tests constructed directly with the hand-written stub, following
  `OrdersControllerTests`/`CustomersControllerTests` conventions (`ProblemDetailsFactory`
  setup only when a `Problem()` path is under test).
- Follow `Method_Scenario_ExpectedResult` naming, and extend the *ExpectedResult* segment
  to name every assertion you add (e.g. `_ThrowsAndPersistsNothing`).
- Keep tests focused on the new endpoint — do not touch or "fix" unrelated existing tests.

## Documentation

Update the endpoint table in `README.md` to list the new route, verb, and a one-line
description, matching the existing table's formatting exactly.

## Verification

Run the full solution test suite (not just the new tests) and confirm it's green before
reporting done:

```
dotnet test
```

If any pre-existing, unrelated test fails, report it — don't silently work around it or
alter it to pass.

## Scope discipline

Touch only what this endpoint requires. Don't refactor neighbouring code, don't fix other
backlog items you happen to notice, and don't remove or edit existing `// BUG:` / `// NOTE:`
comments — see CLAUDE.md's rule on this.
