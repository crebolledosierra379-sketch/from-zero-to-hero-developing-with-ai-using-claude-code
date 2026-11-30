# Before You Start: Environment and Code Setup Guide

This guide covers everything you need to set up your development environment and
run the sample code for this course. There's no Azure infrastructure to create
here: everything runs locally. The only cloud services involved are Claude Code
itself and, from the Git, GitHub, and PR Workflows section onward, a GitHub
repository of your own.

## Prerequisites

### Development Tools

| Tool | Purpose | Install Link |
| --- | --- | --- |
| Claude Code (CLI) | The whole point of the course | [Claude Code setup](https://code.claude.com/docs/en/setup) |
| Claude Pro or Max subscription, or a Claude Console account | Signing in to Claude Code | [Claude pricing](https://claude.com/pricing) |
| Visual Studio Code | Editor and diff viewer next to the CLI | [Visual Studio Code](https://code.visualstudio.com/) |
| .NET 10 SDK | Build and run both demo projects | [Download .NET](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) |
| Git (Git for Windows on Windows) | Committing, branching, worktrees, and the Bash tool Claude Code uses on Windows | [Git](https://git-scm.com/downloads) |
| GitHub account and GitHub CLI (`gh`) | Issues, pull requests, and GitHub Actions, from the Git, GitHub, and PR Workflows section onward | [GitHub CLI](https://cli.github.com/) |
| Claude desktop app (optional) | The quick tour of its Code area in the Getting Started section | [Claude Desktop help](https://support.claude.com/en/collections/16163169-claude-desktop) |

> I record this course on Windows, using Windows PowerShell for every command.
> Claude Code moves fast, so what you see on screen may differ a bit from your
> version. When in doubt, check the current docs; I link the important ones in
> the README.

> The hook scripts in the Automating, Integrating, and Running Claude Code
> Unattended section are PowerShell scripts, and `.claude/settings.json` starts
> them with `powershell`. On macOS or Linux, install PowerShell 7 and change
> `powershell` to `pwsh` in those hook commands, or rewrite the hooks in your
> shell of choice.

## Install and Sign In to Claude Code

1. Install Claude Code from a PowerShell prompt. Check the
   [setup page](https://code.claude.com/docs/en/setup) for the latest command
   for your platform:

   ```powershell
   irm https://claude.ai/install.ps1 | iex
   ```

2. Run `claude` in any folder and follow the sign-in flow in your browser.
3. Run `claude --version` to confirm the installation.

The Getting Started section walks through installing, signing in, and the
different subscription and Console options in detail, so don't worry if you're
not fully set up yet.

## How the Repository Is Organized

| Folder | Contents |
| --- | --- |
| `section-01`, `section-02` | No demo code. |
| `section-03` to `section-10` | A `start` and an `end` folder for each section. |

Each `start` and `end` folder contains both demo projects:

| Project | Path | Target Framework | Used In |
| --- | --- | --- | --- |
| TaskTrackerCLI | `TaskTrackerCLI/TaskTrackerCLI.csproj` | .NET 10 | Taking Your First Steps with Claude Code |
| OrderManager.API | `OrderManager.API/OrderManager.slnx` | .NET 10 | Every section after that |

`section-03/start` is the untouched starting point of the course. The `end`
folder of a section always matches the `start` folder of the next one, so you
can pick up the course at any section.

> Copy the folder of the section you're working on to a location of your own
> before you start, and work in that copy. Claude Code changes files, and you
> may want the original to compare with.

Start Claude Code from the project folder, not from the section folder. For
OrderManager.API, that's the folder containing `OrderManager.slnx`, because
that's where `CLAUDE.md`, the `.claude` folder, and from later sections on,
`.mcp.json` live:

```powershell
cd section-05/start/OrderManager.API
claude
```

## Run the TaskTrackerCLI

From the `TaskTrackerCLI` folder:

```powershell
dotnet run -- add "Buy milk"
dotnet run -- list
```

Tasks are saved to `tasks.json` next to the binary.

## Run the OrderManager API

OrderManager.API is an ASP.NET Core Web API backed by a local **SQLite**
database (`ordermanager.db`). No SQL Server, no connection strings to configure.

### 1. Build and test

From the folder containing `OrderManager.slnx`:

```powershell
dotnet build OrderManager.slnx
dotnet test OrderManager.slnx
```

> In the starting states up to the Polishing Your Codebase with Claude Code
> section, the build reports `NU1903` warnings about vulnerable packages. That's
> intentional: we find and fix them with Claude Code during that section.

### 2. Run it

```powershell
dotnet run --project OrderManager.API
```

There are no migrations to apply. The API creates `ordermanager.db` next to the
API project the first time it starts and seeds it with demo customers and
products. Delete the file whenever you want a fresh database; it's recreated on
the next run.

Then open `http://localhost:5070/openapi/v1.json` to see the OpenAPI document,
or `http://localhost:5070/api/products` to see some data.

## Prepare GitHub for the Git, GitHub, and PR Workflows Section

From that section on, the course pushes branches, opens pull requests, and runs
GitHub Actions. You'll need a GitHub repository of your own for that, with
OrderManager.API at its root:

1. Copy `section-07/start/OrderManager.API` to a folder of your own.
2. Turn it into a Git repository and commit the starting state to `main`:

   ```powershell
   git init -b main
   git add .
   git commit -m "Initial commit"
   ```

3. Sign in to the GitHub CLI and create the repository from that folder:

   ```powershell
   gh auth login
   gh repo create <your-repo-name> --private --source . --push
   ```

During the section, `/install-github-app` installs the Claude GitHub App on that
repository and stores the `CLAUDE_CODE_OAUTH_TOKEN` repository secret the
workflows use. You need admin rights on the repository for that, which you have
on a repository you created yourself.

## A Few Things That Aren't in the Repository

Some files are personal or generated, so they're deliberately left out:

- `.claude/settings.local.json`: your personal settings for a project. Claude
  Code creates it when you approve permissions or choose personal options.
- `ordermanager.db`: recreated on the first run, as described above.
- `.claude/worktrees/`: the Git worktrees Claude Code creates for isolated
  subagents in the Orchestrating Multiple Agents in Claude Code section.

Ready to go, I hope you'll enjoy the course! 🚀
