# OrderManager.API — Backlog

This file lists the known issues and small features that the course will work through. Items are intentionally seeded in the starter code so we have something real for Claude Code to do.

## Bugs

- **B-1**: `POST /api/orders` does not validate that `Lines` is non-empty. Empty orders get created. COMPLETED (controller guard plus service backstop; non-positive quantities are rejected too)
- **B-2**: `OrderLine.UnitPrice` is never copied from `Product.UnitPrice` when creating an order, so `OrderDto.Total` is always `0`. **OPEN**: still reproduces (`POST /api/orders` returns `unitPrice: 0`, `total: 0`); the `// BUG:` comment is still in `OrderService.CreateAsync`.

## Smells

- **S-1**: `OrderService` mixes validation, mapping, logging, and persistence in one class. **OPEN**: not refactored; the `// NOTE:` comment and `private static Map` remain in `OrderService`.
- **S-2**: `OrderRepository.GetAllAsync()` does not `Include` related data, and `OrderService.GetAllAsync()` re-fetches each order by id (classic N+1). COMPLETED (`OrdersWithDetails()` includes everything; verified by `OrderServiceQueryCountTests`)

## Features

- **F-1**: Add a discount code to orders. COMPLETED
- **F-2**: Add pagination to `GET /api/orders` COMPLETED

## Hardening

- **E-1**: Centralized exception handling: caller-correctable order failures return 400 and unexpected exceptions return a generic 500, without exposing exception messages. COMPLETED (`OrderValidationException` + `GlobalExceptionHandler`)
- **D-1**: Vulnerable transitive dependencies (`Microsoft.OpenApi` 2.0.0, `SQLitePCLRaw.lib.e_sqlite3` 2.1.11). COMPLETED (EF Core / OpenApi packages at 10.0.10 plus direct overrides; the audit reports none)

## Production gaps (open)

- **A-1**: No authentication or authorization. All endpoints are anonymous, so anyone can create orders and read any order or customer's orders by id. **OPEN, production blocker.**
- **D-2**: On a fresh SQLite database only the `SAVE10` discount seed persists; `SAVE20`, `PAUSED30` and `EXPIRED50` are rejected by the `CK_DiscountCodes_Percentage` check because SQLite stores `decimal` as TEXT. **OPEN**, found while verifying the docs.
