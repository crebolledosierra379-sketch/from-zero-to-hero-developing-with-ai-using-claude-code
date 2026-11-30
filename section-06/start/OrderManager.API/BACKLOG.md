# OrderManager.API — Backlog

This file lists the known issues and small features that the course will work through. Items are intentionally seeded in the starter code so we have something real for Claude Code to do.

## Bugs

- **B-1**: `POST /api/orders` does not validate that `Lines` is non-empty. Empty orders get created.
- **B-2**: `OrderLine.UnitPrice` is never copied from `Product.UnitPrice` when creating an order, so `OrderDto.Total` is always `0`.

## Smells

- **S-1**: `OrderService` mixes validation, mapping, logging, and persistence in one class. 
- **S-2**: `OrderRepository.GetAllAsync()` does not `Include` related data, and `OrderService.GetAllAsync()` re-fetches each order by id (classic N+1). 

## Features

- **F-1**: Add a discount code to orders. COMPLETED
- **F-2**: Add pagination to `GET /api/orders` COMPLETED
