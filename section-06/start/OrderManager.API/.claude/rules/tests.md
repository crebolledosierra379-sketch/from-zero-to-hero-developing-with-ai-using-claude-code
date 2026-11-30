---
description: xUnit conventions, in-memory database setup, and targeted test execution for OrderManager.API.Tests
globs: OrderManager.API.Tests/**/*.cs
---

# Test conventions

xUnit 2.9.3 via VSTest. `Xunit` is a **global using** (declared in the csproj) — don't add `using Xunit;`.

## Naming

`Method_Scenario_ExpectedResult`, where *Method* is the service method (`CreateAsync_…`) or the controller action (`Create_…`).

The scenario segment takes a `With…` prefix for request-shape cases and a bare noun for not-found cases — follow whichever the neighbouring tests use:

```
CreateAsync_WithEmptyLines_ThrowsAndPersistsNothing
CreateAsync_UnknownProduct_Throws
GetByCustomerIdAsync_KnownCustomer_ReturnsOnlyTheirOrdersNewestFirst
Create_WithEmptyLines_Returns400ProblemDetails
```

The *ExpectedResult* segment must name everything the test asserts — if you add `Assert.Empty(db.Orders)` to a `_Throws` test, it becomes `_ThrowsAndPersistsNothing`.

## In-memory database setup

Use the existing helpers in `OrderServiceTests`; don't hand-roll a context.

```csharp
using var db = CreateDb();              // fresh Guid-named database per test
var service = CreateService(db);        // real repositories + NullLogger
```

`CreateDb()` seeds:

| | |
|---|---|
| Customer `1` | "Acme" |
| Product `1` | "Widget", `UnitPrice` 10.00, stock 100 |
| Product `2` | "Gadget", `UnitPrice` 25.00, stock 50 |

Add extra rows in the test body (`db.Customers.Add(...)`, `db.SaveChanges()`) rather than changing `CreateDb()` — other tests depend on its exact contents, and `GetAllAsync_WhenEmpty_ReturnsEmptyList` breaks if orders are seeded there.

`CreateAsync` stamps `CreatedAt` from `DateTime.UtcNow`, so ordering-sensitive tests must seed `Order` rows directly with explicit `DateTime(..., DateTimeKind.Utc)` values instead of creating them through the service.

### What the in-memory provider cannot verify

`Microsoft.EntityFrameworkCore.InMemory` doesn't enforce FK constraints, translate LINQ to SQL, or match SQL ordering semantics. It cannot validate `Include` correctness, N+1 behaviour, `Skip`/`Take` reaching SQL, or ordering stability — LINQ's `OrderBy` is a *stable* sort while SQL `ORDER BY` is not, so a tie-breaking bug passes here and fails against a real database. Relationship fixup also populates navigations that a real request would leave `null`. Use SQLite in-memory if a test depends on any of that.

## Stubs

`IOrderService` has three implementations: `OrderService`, `RecordingOrderService` (`OrdersControllerTests`), and `StubOrderService` (`CustomersControllerTests`). Adding an interface member breaks both stubs — update them in the same change.

Controller tests construct the controller directly. See `.claude/rules/controllers.md` for the `ProblemDetailsFactory` setup and the assertions to make.

## Running tests

```powershell
dotnet test                                                           # all
dotnet test --filter "FullyQualifiedName~OrdersControllerTests"       # one class
dotnet test --filter "FullyQualifiedName~CreateAsync_WithEmptyLines"  # one test
dotnet test --filter "FullyQualifiedName~GetByCustomerIdAsync"        # one method's tests
```

Builds emit pre-existing `NU1903` advisories; filter them out when scanning output:

```powershell
dotnet test --nologo -v q 2>&1 | Select-String -NotMatch 'NU1903'
```
