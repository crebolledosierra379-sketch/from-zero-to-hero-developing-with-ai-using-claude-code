# OrderManager.API

ASP.NET Core (.NET 10) Web API used as the main demo project from **Section 4** onward in the Claude Code course.

## Stack

- ASP.NET Core Web API (controllers)
- Entity Framework Core + SQLite
- xUnit for tests

## Layout

```
OrderManager.API/
  Controllers/    Orders, Products
  Services/       OrderService (intentionally a bit fat)
  Repositories/   Order, Product, Customer
  Entities/       Customer, Product, Order, OrderLine
  Data/           OrderManagerDbContext (with seed data)
  Dtos/           CreateOrder, OrderDto, OrderLineDto

OrderManager.API.Tests/
  OrderServiceTests.cs
```

## Run

```powershell
dotnet run --project OrderManager.API
```

The SQLite database (`ordermanager.db`) is created on first run with seeded customers and products.

## Test

```powershell
dotnet test
```

## Known issues (on purpose)

This project ships with a small backlog of bugs, smells, and TODOs. See [`BACKLOG.md`](./BACKLOG.md). Sections 5 and 6 of the course work through them with Claude Code.
