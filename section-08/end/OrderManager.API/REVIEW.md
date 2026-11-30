# REVIEW.md

Review guidance for pull requests in this repository. Read `CLAUDE.md` first for architecture, layer boundaries, and the deliberately seeded `BACKLOG.md` items.

## Important findings

Flag these prominently:

- **Incorrect totals.** Order totals, line totals, or rounding that don't match the lines and quantities.
- **Wrong discount calculations.** Percentage applied incorrectly, applied to the wrong base, or an unknown, inactive, or expired code accepted.
- **Unit prices not persisted.** `OrderLine.UnitPrice` must be captured from the product at order time; later product price changes must not alter existing orders.
- **Unexpected exception details.** Anything other than `OrderValidationException` must reach the client as a generic 500 via `GlobalExceptionHandler`, with no message or stack disclosure. Also flag `try/catch` added to a controller action.
- **Database access outside repositories.** `DbContext` or entity use in controllers or services; queries, `Include`s, and `SaveChangesAsync` belong in `Repositories/`.
- **Behavior changes without focused tests.** New or changed behavior needs a test that would fail without it, following `.claude/rules/tests.md`.

## Also check

- Layer boundaries: controllers use `IOrderService` only; services don't return entities; `OrderMapper.Map` is the only entity-to-DTO translation.
- Not-found signalling: services return `null` and controllers return `NotFound()`. A missing customer is 404; a customer with no orders is `200 []`.
- Request-shape guards exist in both the controller (`Problem()` with a shared `detail` constant) and the service.
- Read queries keep the `Include` chain (no lazy loading). Passing in-memory tests don't prove it.
- Interface changes update all `IOrderService` implementations, including the test stubs.

## Limit

Keep style-only feedback to a minimum: naming, formatting, and comment wording are not worth a comment unless they cause a real problem. Don't flag or remove `// BUG:` / `// NOTE:` comments or backlog items the PR doesn't touch.
