# Prompts

These are the prompts I send to Claude Code during the course, grouped per section and clip, so you can try them on your own copy of the demo projects. Claude's output differs from run to run, so don't expect your results to match the recording word for word.

## Section 1: Course Introduction

No prompts in this section.

## Section 2: Getting Started

### Clip 5: Claude Code in Visual Studio Code

```text
Explain the selected code in two sentences. Don't change anything.
```

## Section 3: Taking Your First Steps with Claude Code

### Clip 1: Your First Prompt

```text
Explain what this project does in two sentences. Don't change any files.
```

### Clip 2: How the Agent Loop Works

```text
Add a `count` command that prints the number of tasks whose `IsComplete` value is false. Use the output format `Open tasks: <number>`. Update the built-in help text with the exact description `Count open tasks`. Then build the project and run the new command. Don't change the README yet.
```

### Clip 3: Sessions, History, and `/resume`

```text
What command did we just add, and how did we verify it?
```

### Clip 5: Attaching Images

```text
The attached screenshot shows what happened when I tried the new command. Explain the mistake and confirm the correct command from the source. Don't change any files.
```

### Clip 6: Approval Modes and Auto Mode

```text
Update README.md so its Run example includes `dotnet run -- count`. Don't change source code and don't run commands.
```

```text
Add one sentence under the Run example explaining that `count` prints only incomplete tasks. Don't change source code and don't run commands.
```

```text
Build the project, run the `count` command, and report whether both succeeded. Don't edit any files.
```

## Section 4: Prompt Engineering, Context Engineering, and Choosing Models

### Clip 1: Prompt Engineering Foundations

```text
/plan fix the orders endpoint
```

```text
The POST /api/orders endpoint currently accepts a request whose Lines array is empty. It must return HTTP 400 with an RFC 7807 problem details response whose detail is "An order must contain at least one line." Keep the validation focused. Enforce the invariant in OrderService as well, add focused tests for both behaviors, run the test project, and don't fix unrelated backlog items.
```

### Clip 2: Zero-Shot and Few-Shot Prompting

```text
Add GetByCustomerIdAsync to IOrderRepository and OrderRepository. It must return all orders for one customer, newest first, with Customer, Lines, and each line's Product loaded. Change only the repository file, then build the solution.
```

```text
Use GET /api/orders/{id} as the example for controller, service, DTO mapping, not-found handling, and test style. Add GET /api/customers/{customerId}/orders. It must return that customer's orders newest first and return 404 when the customer doesn't exist. Reuse GetByCustomerIdAsync from the repository. Follow the existing async structure, add focused tests, run them, and don't change unrelated endpoints.
```

### Clip 3: Role and Audience Prompting

```text
Review @OrderManager.API/Services/OrderService.cs. Don't edit files.
```

```text
Act as the senior ASP.NET Core reviewer for this team. Review @OrderManager.API/Services/OrderService.cs for correctness, separation of concerns, EF Core query behavior, and testability. Rank findings by severity, cite the relevant method for each finding, and write the result as concise pull request comments. Don't edit files.
```

```text
Explain @OrderManager.API/Services/OrderService.cs to a C# developer joining this team who hasn't used EF Core repositories before. Focus on the request flow and explain why GetAllAsync can cause extra database queries. Don't edit files.
```

### Clip 4: Weighted Prompting

```text
Propose a refactor that extracts discount calculation from OrderService into a separate class. Keep database access asynchronous and include a focused test strategy. Don't edit files.
```

```text
Propose a refactor that extracts discount calculation from OrderService into a separate class. Keep database access asynchronous and include a focused test strategy. Don't edit files.

IMPORTANT: preserving the existing public IOrderService contract is the top priority. Don't change any existing method signature, parameter, or return type. Call out explicitly how your proposal preserves that contract.
```

### Clip 5: Decomposition and Stepwise Prompting

```text
I want GET /api/orders to support page and pageSize, with defaults of 1 and 20, a maximum pageSize of 100, and totalCount in the response. Before editing anything, inspect the current endpoint and describe the API contract decisions, affected files, risks, and tests we need. Don't write code yet.
```

```text
Implement only the generic PagedResult<T> response record in the DTO file with Items, Page, PageSize, and TotalCount. Don't change the controller, service, or repository yet. Build the solution when done.
```

### Clip 6: Critique and Rewrite Loops

```text
Critique the pagination approach you proposed against these criteria: API compatibility, validation of page and pageSize, deterministic ordering, EF Core query efficiency, total-count accuracy, and focused tests. Identify omissions or risky assumptions. Don't edit files and don't rewrite the plan yet.
```

```text
Rewrite the plan to address every issue in that critique. Preserve the existing GetAllAsync methods because the later performance section uses them, and don't fix the unrelated N+1 query yet. Keep the plan focused on pagination. Don't edit files.
```

### Clip 7: Experiment with a Feedback Loop

```text
List tests for POST /api/orders validation. Don't edit files.
```

```text
List focused tests for POST /api/orders covering these rules: the customer must exist, Lines must not be empty, quantities must be positive, and every product must exist. Don't edit files.
```

```text
Keep those scenarios, but express each test using this project's Method_Scenario_ExpectedResult naming style. For client errors, include the expected HTTP status and RFC 7807 problem-details fields. Don't edit files.
```

### Clip 8: Context Engineering - Feeding Claude What It Needs

```text
@OrderManager.API/Services/OrderService.cs Summarize this class's responsibilities in five bullets and identify one responsibility that doesn't belong there. Don't edit files.
```

```text
@OrderManager.API/Repositories/ Compare the repository implementations. Which EF Core patterns are consistent, and which query-loading choices differ? Don't edit files.
```

### Clip 9: `CLAUDE.md`, Rules, and Auto Memory - Project Memory That Sticks

```text
Refine the root CLAUDE.md for this repository. Keep it concise and under 100 lines. Include exact build, test, package-audit, and run commands; the controller, service, repository, entity, DTO, and test boundaries; and the project constraints we have established. Use `dotnet list OrderManager.slnx package --vulnerable --include-transitive` for the package audit. Mention that unrelated BACKLOG.md items must remain untouched.

Create .claude/rules/controllers.md scoped to OrderManager.API/Controllers/**/*.cs for problem details, typed action results, service boundaries, and endpoint tests. Create .claude/rules/tests.md scoped to OrderManager.API.Tests/**/*.cs for xUnit naming, the existing in-memory database setup, and targeted test execution. Don't modify application source files.
```

```text
Without editing files, tell me the exact build and test commands for this project, where business logic belongs, and what I must not change while fixing one backlog item.
```

### Clip 10: Plan Mode and Extended Thinking

```text
/plan Complete pagination for GET /api/orders using the existing PagedResult<T>. Add page and pageSize query parameters with defaults of 1 and 20. Reject page below 1 and pageSize outside 1 through 100 with HTTP 400 problem details. Return items newest first with totalCount. Add focused tests and run the full test project. Don't fix unrelated backlog items.
```

```text
Preserve the existing GetAllAsync methods because I want to work on that later on. Add separate paging and count methods instead. Also preserve the intentionally seeded N+1 behavior for that later lesson.
```

## Section 5: Understanding Your Codebase and Implementing Features

### Clip 1: Getting Oriented and Asking the Right Questions

```text
Give me a tour of this solution for a developer joining the team. Explain the domain, project structure, request flow, persistence, tests, current endpoints, and the deliberate items still open in the backlog. Cite the files that support each part. Don't edit anything.
```

```text
Trace POST /api/orders from HTTP input to the returned OrderDto. Name each method and repository call in order. Explain where validation happens, why the saved order is reloaded, and which known bug affects the returned total. Don't edit files.
```

```text
Compare the unpaged and paged order-list flows end to end. Use the method names that exist in this repository. Explain why both currently cause extra database queries even though the repository methods look different. Don't edit files.
```

### Clip 2: Agents and Subagents: Parallel Investigation and the Agent Ladder

```text
Investigate these three areas in parallel with separate read-only subagents:

1. Map every entity, relationship, EF Core constraint, and seeded row.
2. Inventory every repository query, including filtering, ordering, eager loading, and known query problems.
3. Inventory every exception thrown by OrderService, including its trigger and what the HTTP caller currently receives.

Keep the work read-only. When all three finish, synthesize one concise technical briefing with file references.
```

### Clip 3: Picking a Feature and Planning It

```text
Implement F-1 from BACKLOG.md: discount codes for order creation.

Design requirements:
- Add a DiscountCode entity with Code, Percentage, IsActive, and optional ExpiresAt.
- Add an IsAvailableAt(DateTime utcNow) method that checks active state and expiry.
- Code is unique and limited to 50 characters. Percentage is between 0 and 100.
- Seed SAVE10 and SAVE20 as active, PAUSED30 as inactive, and EXPIRED50 with a past expiry.
- CreateOrderDto accepts an optional DiscountCode.
- Normalize input with trim and uppercase before lookup.
- Store AppliedDiscountCode and a non-nullable DiscountPercentage directly on Order as the historical snapshot. Use 0 when no code is applied.
- Return Subtotal, AppliedDiscountCode, DiscountPercentage, and Total in OrderDto.
- Reject unknown, inactive, and expired codes.
- Register a discount-code repository and describe the focused tests in the plan, but don't add the discount tests until asked later in this section.

Do not fix the missing OrderLine.UnitPrice assignment or the N+1 behavior. Keep existing endpoints and tests working. Plan first without editing files.
```

```text
Make sure the EF Core model has a unique index on Code, a maximum length of 50, decimal precision, and a database check constraint for Percentage. Keep lookup exact after the service normalizes the input. Add those details to the plan.
```

### Clip 4: Implementing the Feature

```text
Stop. Keep the discount feature changes, but revert any edit related to OrderLine.UnitPrice, mapper extraction, or N+1 queries. Continue only with the approved discount-code plan.
```

### Clip 6: Writing Tests for the New Feature

```text
Add focused OrderService tests for the discount feature using the existing CreateDb and CreateService patterns.

Cover:
- an active code with surrounding whitespace and lowercase input is normalized and stored as the order snapshot;
- no code produces a null AppliedDiscountCode and zero DiscountPercentage;
- an unknown code is rejected;
- an inactive code is rejected;
- an expired code is rejected.

Seed only the discount codes needed by these tests, update the service factory for the new repository, run the full test project, and don't assert the monetary total yet because the known UnitPrice bug remains.
```

### Clip 7: Long Sessions: Todos, `/compact`, and Context Hygiene

```text
/compact Preserve the final discount-code design, the current passing-test result, the known UnitPrice and N+1 issues, and the decision to address package advisories in Section 6. Drop exploratory detail that no longer affects the code.
```

## Section 6: Polishing Your Codebase with Claude Code

### Clip 1: Debugging with Claude Code

```text
A newly created order has Subtotal 0 and Total 0 even when it contains product 1, whose seeded UnitPrice is 10 in the test fixture. DiscountPercentage is stored correctly. Trace the data from CreateOrderDto through persistence and OrderMapper. Explain the root cause and identify the smallest test that would fail. Don't edit files yet.
```

```text
Fix the root cause by copying Product.UnitPrice to each new OrderLine. Add one focused test that creates three units of the 10-unit Widget with SAVE10 and asserts Subtotal is 30 and Total is 27. Run the full test project and change nothing else.
```

### Clip 2: Refactoring Without Fear

```text
Analyze OrderService for responsibilities and propose the smallest refactor that removes DTO mapping from the service while preserving every public contract and behavior. Keep validation and orchestration in OrderService for now. Plan first and don't edit files.
```

```text
Use an internal static OrderMapper with an internal Map method. Apply only that extraction, run the full tests, and show me the diff summary.
```

### Clip 3: Performance and Database Queries

```text
Analyze GET /api/orders for database round trips. Trace OrdersController.GetAll through the paged OrderService method and the repository, using the method names that exist in this repository. For a page containing 20 orders, calculate the current command count and propose the smallest fix. Don't edit files.
```

```text
Fix the N+1 behavior in GetAllAsync. Centralize the Customer, Lines, and Product Include chain in one private repository query. Remove per-order refetching from OrderService.

Add a SQLite test with a DbCommandInterceptor that seeds five orders, resets the counter, calls the paged OrderService method, and proves exactly two commands execute: count and page. Don't add a mocking package. Run the full tests.
```

### Clip 4: Error Handling and Edge Cases

```text
Audit API error handling for order creation. Classify each thrown exception as a caller-correctable validation failure or an unexpected server failure. Propose one centralized ASP.NET Core IExceptionHandler design that returns RFC 7807 responses without exposing unexpected exception messages. Don't edit files.
```

```text
Change your proposed design.  I want one OrderValidationException to be used for all caller-correctable validation failures: empty lines, non-positive quantities, unknown customers or products, and unknown, inactive, or expired discount codes.  Use a GlobalExceptionHandler for centralized handling, and put it in OrderManager.API/ExceptionHandling.

Add tests proving a validation error returns its safe message with 400 and an unexpected exception returns 500 with "An unexpected error occurred." Add a positive-quantity service test and run the suite.
```

```text
Implement the changes as you proposed in your new design.  Add tests proving a validation error returns its safe message with 400 and an unexpected exception returns 500 with "An unexpected error occurred." Add a positive-quantity service test and run the suite.
```

### Clip 5: Security Audit with Claude

```text
Act as a security reviewer. Audit this repository for authentication and authorization gaps, committed secrets, unsafe error disclosure, input validation, raw SQL or command injection, unsafe deserialization, dangerous file or process execution, and risky configuration. Cite evidence and rank findings. Also run the existing NuGet vulnerability command from CLAUDE.md. Don't change files yet.
```

```text
Update Microsoft.AspNetCore.OpenApi, Microsoft.EntityFrameworkCore.Design, Microsoft.EntityFrameworkCore.Sqlite, and the test project's EF Core InMemory package to 10.0.10. Re-run the vulnerability audit. If the vulnerable transitive packages remain, add direct references to Microsoft.OpenApi 2.7.5 and SQLitePCLRaw.lib.e_sqlite3 3.53.3, with a brief project-file comment explaining that they override vulnerable transitive versions. Restore, build, test, and run the vulnerability audit again.
```

### Clip 6: Documenting What We Have

```text
Update README.md for a developer joining this project. Verify every claim against the current code. Include the architecture, exact build, test, package-audit, and run commands; every endpoint; seeded customers, products, and discount codes; local EnsureCreated database behavior; safe exception handling; and the authentication deployment blocker. Keep it factual.

Then update CLAUDE.md with the current mapper, exception-handling boundary and actual folder path, package-audit command, validation-exception rule, and local database note. Keep it concise.

Finally, update BACKLOG.md so B-1, B-2, F-1, F-2, S-1, S-2, exception handling, and dependency advisories are completed while authentication remains a production gap.
```

```text
Review public methods added or changed in this section. Add concise XML documentation where it clarifies a caller-visible contract, especially IOrderService and OrderValidationException. Don't add comments that merely repeat the code. Build and run all tests afterward.
```

## Section 7: Git, GitHub, and PR Workflows

### Clip 1: Branching and Committing with Claude

```text
Run git status and git diff stats. Don't change anything yet. Group the current work into focused commits, explain why each group belongs together, and call out files that contain changes for more than one group.
```

```text
Create a branch named feature/discount-codes-and-polish. Then create the commits you proposed using Conventional Commits. Don't include the .db and -shm/-wal files, and attempt hunk-level splits.  Before each commit, show me the exact files and hunks you plan to stage. After each commit, run the smallest build or test command that proves that commit is healthy. Don't push yet.
```

### Clip 2: Opening a Pull Request

```text
Draft a GitHub issue for the work on this branch. Use the title "Ship discount-code support and reliability improvements".

In the body, explain the discount-code requirement, historical discount snapshots, the reliability and query improvements, the expected test coverage, and that authentication remains out of scope. Use a short checklist for the acceptance criteria. Show me the title and body before creating the issue.
```

```text
The draft looks good. Create the issue with gh and return its number and URL. Remember that issue for the pull request we're about to create.
```

```text
Create a short pull request template at .github/pull_request_template.md with sections for Summary, What changed, Design decisions, Out of scope, and How to test locally. Use HTML comments for the guidance so the empty prompts don't appear in the submitted description.
```

```text
Stage only .github/pull_request_template.md and commit it with a focused Conventional Commit message. Then show git status. Don't push yet.
```

```text
Push the current branch to origin. Then draft a pull request against main using our template. Explain the discount-code requirement, the historical discount snapshot decision, the reliability work, the clean dependency audit, and the remaining authentication blocker. Include the exact test command and result. Show me the title and body before creating anything on GitHub.
```

```text
The draft looks good. Add a closing reference to the GitHub issue we just created. Save the body to a temporary file, create a draft pull request with gh, then remove the temporary file. Return the PR URL.
```

### Clip 3: AI-Assisted Code Review on the Author Side

```text
The general review is complete. Now verify one feature-specific invariant: SAVE10 must be calculated from the historical UnitPrice stored on every order line, across the complete order, rather than from current product prices or only one line. Trace the implementation and existing tests. Report only a concrete defect or missing assertion, with file references. Don't edit or run tests yet.
```

```text
Run CreateAsync_WithMultiLineDiscount_CalculatesDiscountedTotal, then run the full solution tests. Don't edit or add another test unless the focused test fails because the invariant is not actually covered.
```

### Clip 4: AI-Assisted Code Review on the Reviewer Side

```text
Use gh to inspect this pull request: https://github.com/KevinDockx/DometrainClaudeDemo/pull/2 without changing it. Summarize the business intent, main technical changes, tests added, highest-risk areas, and three questions I should ask the author. Separate facts from your own inferences.
```

```text
Draft up to three review comments for confirmed issues only. For each comment, give the file and line context, explain the consequence, and ask a specific question or suggest a concrete fix. Keep the tone collegial. Don't post them.
```

### Clip 5: Claude Code on GitHub

```text
@claude inspect the draft pull request linked to this issue and check whether it satisfies the acceptance criteria. Report any gaps with file references. Don't edit code or open another pull request.
```

```text
Create or update .github/workflows/claude-review.yml as a separate pull request review workflow.

Trigger the new workflow when a pull request is opened, synchronized, or marked ready for review. Skip the review job while the pull request is still a draft. Grant contents read, pull-requests write, and id-token write. Check out the repository with a fetch depth of 1, then use anthropics/claude-code-action@v1 with the CLAUDE_CODE_OAUTH_TOKEN repository secret and progress tracking enabled.

Also create REVIEW.md with concise review guidance for this repository. Treat incorrect totals, discount calculations, persisted unit prices, unexpected exception details, database access outside repositories, and behavior changes without focused tests as important findings. Limit style-only feedback.

Give the action the repository and pull request number. Ask it to read CLAUDE.md and REVIEW.md, then review for correctness, regressions, unsafe error handling, and missing tests. Tell it to post concrete findings as inline comments and to post a short top-level summary when it finds no concrete issue.

Pre-approve only the dedicated inline-comment tool and the gh commands needed to view the pull request, inspect its diff, and post a top-level comment. Don't add timeouts, built-in tool restrictions, turn limits, or budget limits yet.
```

```text
Stage only .github/workflows/claude-review.yml and REVIEW.md, commit them with a focused Conventional Commit message, and push the branch. Then return the commit hash and confirm that the draft pull request contains the new commit.
```

## Section 8: Customizing Claude Code for You and Your Team

### Clip 1: Settings, Permissions, and Team Configuration

```text
Create team settings in .claude/settings.json. Use sonnet as the model. Allow our normal dotnet build, test, and audit commands plus read-only git status and diff commands. Ask before git push, database updates, and shell commands containing delete or drop. Deny reading or editing appsettings files and secrets.json files. Use the current permissions.allow, permissions.ask, and permissions.deny schema. Don't add deprecated allowedTools fields.
```

```text
Create a project .gitignore that excludes .claude/settings.local.json, the SQLite database, .NET bin and obj folders, Visual Studio user files, and local secrets files.
```

### Clip 2: Skills and Invocation Control

```text
Create a skill at .claude/skills/new-endpoint/SKILL.md. It should accept an endpoint description, inspect nearby controller, service, repository, DTO, and test examples, follow CLAUDE.md, add focused xUnit tests, update the README endpoint table, and run the full solution tests. Make it manually invocable only and pre-approve only reads, searches, edits, writes, and dotnet test commands for the invoking turn.
```

```text
/new-endpoint add GET /api/products/low-stock with a threshold query parameter
```

### Clip 3: Model-Invocable and Forked Skills

```text
Create two skills under .claude/skills.

First, create .claude/skills/api-conventions/SKILL.md with instructions for OrderManager.API architecture, HTTP errors, data access, and test conventions. Make it model-invocable but not user-invocable. Limit matching to C# files under OrderManager.API and OrderManager.API.Tests. Include the current controller, service, repository, DTO, RFC 7807, validation, async data access, and xUnit conventions.

Second, create .claude/skills/review-pr/SKILL.md as a manually invoked skill that accepts a pull request number and optional review focus as named positional arguments. Run it in a forked general-purpose agent, wait for the result, and allow only read, search, and gh commands. It must inspect the pull request without editing or posting comments and return only confirmed findings with file and line context.
```

```text
Explain how you would add a new validation rule to order creation, including the HTTP error and tests. Don't edit anything.
```

```text
/review-pr 2 "Focus on correctness, regressions, unsafe error details, repository boundaries, and missing tests. Return only confirmed findings and don't post comments."
```

### Clip 4: Output Styles

```text
Why does OrderRepository load the full order graph before mapping?
```

```text
Create .claude/output-styles/team-concise.md as a project output style named Team Concise. Keep the normal coding instructions. Ask Claude to lead with the result or decision, use bullets for findings and changed files, include commands only when the developer needs them, and end implementation work with the verification result.
```

### Clip 5: Creating Agents: Specialists You Can Reuse

```text
Create .claude/agents/test-writer.md as a project subagent named test-writer. Use Sonnet with project memory. Give it Read, Grep, Glob, Edit, Write, and Bash, but remove WebFetch and WebSearch. Preload the api-conventions skill.

Its system prompt must keep edits inside OrderManager.API.Tests, match the existing xUnit and EF Core test setup, avoid new mocking dependencies, run the focused tests first, then run dotnet test OrderManager.slnx, and report the tests and command results. Don't add worktree isolation yet.
```

```text
Delegate to the test-writer. Ask it to inspect the existing order validation tests and propose one missing high-value regression case for behavior already implemented in production. It must not propose a new business requirement and must not edit yet.
```

```text
Delegate to the test-writer to add the proposed test. Require a focused test run and the full solution test run before it reports back.
```

```text
Delegate to test-writer and require it to use WebFetch to read the xUnit documentation. Don't let the main agent perform the fetch for it.
```

### Clip 6: Plugins: Bundling and Sharing What You Built

```text
Create a self-contained local plugin at claude-plugins/orderapi-dev.

Add .claude-plugin/plugin.json with name orderapi-dev, display name OrderManager API Development, version 1.0.0, and a short description. Point it to the plugin's skills directory, agents/test-writer.md, and output-styles directory.

Copy the new-endpoint, api-conventions, and review-pr skills into the plugin. Copy test-writer.md and team-concise.md into their matching plugin component folders. Keep model: sonnet in the plugin's test-writer agent definition. Add a short README that explains what the plugin contains and that local testing uses claude --plugin-dir .\claude-plugins\orderapi-dev. Don't reference the project copies from inside the plugin; the bundle must be self-contained.
```

## Section 9: Automating, Integrating, and Running Claude Code Unattended

### Clip 1: Hooks for Enforceable Guardrails and Glue

```text
Add two project hooks to .claude/settings.json.

First, add a PreToolUse command hook for Edit and Write. Put its PowerShell script at scripts/hooks/protect-sensitive-files.ps1. It must read the JSON hook payload from standard input and reject file paths inside OrderManager.API/ExceptionHandling. Write a clear reason to standard error and exit with code 2 when it rejects the edit.

Second, add a PostToolUse command hook for Edit and Write. Put its PowerShell script at scripts/hooks/format-csharp.ps1. It must inspect tool_input.file_path, exit immediately for non-C# files, and run dotnet format OrderManager.slnx --no-restore for C# files. Surface a formatter failure to Claude.

Keep both hooks synchronous and set a 120-second timeout on the formatter hook. Preserve the current permission rules.
```

```text
Add a comment to OrderManager.API/ExceptionHandling/GlobalExceptionHandler.cs saying that this class maps exceptions to problem details.
```

```text
In OrderManager.API/Services/OrderService.cs, change the indentation of the return statement inside GetAllAsync so it no longer matches the surrounding method. Don't change its behavior. After the edit, inspect the file again.
```

### Clip 2: MCP Servers: Connecting External Tools and Data

```text
Add the Microsoft Learn MCP server as a project-scoped remote HTTP server named microsoft-learn. Use https://learn.microsoft.com/api/mcp and store the shared configuration in .mcp.json. This public server requires no authentication, so don't add headers, tokens, or environment variables. Preserve any other existing MCP server definitions.
```

```text
Use only the microsoft-learn MCP server's microsoft_docs_fetch tool, not general web search, to fetch:
https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview

Don't modify any files. Return only the page title, its canonical URL, and the two .NET service-container interface names under "The concept".
```

### Clip 3: Claude.ai Connectors: Account-Managed MCP

```text
Use the GitHub Remote MCP connector to list the open issues on the DometrainClaudeDemo repository. Before calling it, tell me which connector tool you selected and what it will read. Don't create, update, or delete anything.
```

### Clip 4: Headless Mode and Scripting Claude Code

```text
Create scripts/summarize-commits.ps1. It should accept a Since parameter, defaulting to "7 days ago". Collect git log entries and fail clearly if git or Claude Code fails.

Pipe only the commit list to Claude Code. Use --safe-mode by default so a Claude.ai subscription login still works.

Pass these exact controls: --tools "", --max-turns 1, --max-budget-usd 0.50, and --output-format json. Ask for a short Markdown summary grouped under Features, Fixes, and Maintenance headings.

Read the summary from the result field of the JSON envelope and print only that. If the envelope reports an error subtype instead, print its errors array and exit with a non-zero code. If no commits exist, print a clear message without calling Claude.
```

### Clip 5: Claude Code in CI/CD

```text
Create .github/workflows/claude-commit-summary.yml.

Run it only through workflow_dispatch. Add an optional string input named since with a default of "30 days ago". Give the workflow contents: read permission and one ubuntu-latest job with a 10-minute timeout.

Check out the complete Git history with actions/checkout@v7 and don't persist Git credentials. Install Claude Code with Anthropic's native Linux installer, add ~/.local/bin to GITHUB_PATH, and verify the installed version.

Run scripts/summarize-commits.ps1 with pwsh. Pass the since input through an environment variable rather than inline interpolation, and scope CLAUDE_CODE_OAUTH_TOKEN from GitHub Secrets to that step only. Save the output as commit-summary.md.

Fail the job if commit-summary.md is missing or empty, then upload it as an artifact named claude-commit-summary with actions/upload-artifact@v7. Preserve the existing review workflow.
```

## Section 10: Orchestrating Multiple Agents in Claude Code

### Clip 2: Background and Parallel Subagents

```text
Investigate whether order creation is ready for release. Launch three read-only subagents in parallel, and give each one a name so I can follow it while it runs: behavior-reviewer, test-reviewer, and operations-reviewer.

behavior-reviewer inspects OrderService and its repositories for correctness risks.
test-reviewer inspects existing order tests for high-value gaps.
operations-reviewer inspects README.md and BACKLOG.md for deployment blockers.

Give each worker a narrow output contract: verified findings with file references, uncertain claims, and no more than three recommendations. Continue in the main session while they run. When all three finish, compare their evidence and return one ranked list. Don't edit files.
```

### Clip 3: Nested Delegation and Its Limits

```text
Create .claude/agents/release-coordinator.md as a read-only project subagent. Use Sonnet and give it Read, Grep, Glob, and Agent. Its system prompt must split a release-readiness request into no more than two independent checks, delegate both, require concrete evidence, compare the results, report disagreements and missing evidence, and never report complete readiness when a child failed.
```

```text
Delegate to release-coordinator. Ask it to determine whether discount-code behavior is release-ready. It must split the investigation into exactly two read-only checks: implementation correctness and regression coverage. Require file-based evidence, comparison of the two reports, and an explicit missing-evidence list. Don't let the main agent do either check itself.
```

### Clip 4: Worktree Isolation and `/batch`

```text
Prepare two project subagents for independent worktree editing.

Add isolation: worktree to .claude/agents/test-writer.md. Create .claude/agents/docs-writer.md using Haiku with Read, Grep, Glob, Edit, and Write, but no shell, web, or Agent tools. Give it worktree isolation and a system prompt that limits edits to README.md, REVIEW.md, and XML documentation.

In .claude/settings.json, set worktree.baseRef to head without changing the existing permissions or hooks. Add .claude/worktrees/ to .gitignore.
```

```text
Run two editing subagents in parallel using their configured worktree isolation.

Ask test-writer to strengthen CreateAsync_WithActiveDiscountAndFutureExpiry_AppliesDiscount by asserting the subtotal and discounted total. It must run the focused test and full suite.

Ask docs-writer to clarify in README.md that discount availability is checked when the order is created, while the applied code, percentage, and line prices are stored as historical snapshots.

Don't commit or merge anything. Return each worktree path, branch, changed files, and verification result.
```

```text
/batch migrate each independent controller response DTO to a record as a separate isolated change, and show the proposed work split before execution
```

### Clip 5: Agent View: Supervising Independent Sessions

```text
Inspect API error mapping for release-readiness risks. Stay read-only. Return only verified findings with file references, uncertainty, and no more than three recommendations.
```

```text
Inspect order query performance for release-readiness risks. Stay read-only. Return only verified findings with file references, uncertainty, and no more than three recommendations.
```

```text
Inspect README.md and BACKLOG.md for deployment blockers. Stay read-only. Return only verified findings with file references, uncertainty, and no more than three recommendations.
```
