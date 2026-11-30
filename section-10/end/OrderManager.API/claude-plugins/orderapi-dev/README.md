# orderapi-dev — OrderManager API Development

Self-contained Claude Code plugin for working on OrderManager.API.

## Contents

- **Skills** (`skills/`)
  - `new-endpoint` — scaffold an endpoint end-to-end (controller, service, repository, DTOs, tests). User-invoked only.
  - `api-conventions` — background architecture, HTTP error, data-access and xUnit conventions. Not user-invocable.
  - `review-pr` — read-only review of a GitHub pull request; returns only confirmed findings. User-invoked only.
- **Agent** (`agents/test-writer.md`) — writes and updates xUnit tests in `OrderManager.API.Tests` (`model: sonnet`).
- **Output style** (`output-styles/team-concise.md`) — short, result-first responses.

## Local testing

From the repository root:

```powershell
claude --plugin-dir .\claude-plugins\orderapi-dev
```
