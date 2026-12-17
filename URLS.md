# URL Index

Throughout the course I refer to a variety of links. This is an overview of all those links (and more), so you don't have to type them out ;-)

## Section 1: Course Introduction

No links in this section.

## Section 2: Getting Started

- [Claude Code overview](https://code.claude.com/docs/en/overview): what Claude Code is and where you can run it.
- [Advanced setup](https://code.claude.com/docs/en/setup): system requirements and the install commands for each platform, including the Windows PowerShell installer we use in the course.
- [Authentication](https://code.claude.com/docs/en/authentication): signing in with a Claude subscription, a Console account, or a cloud provider.
- [Claude pricing](https://claude.com/pricing): the current Pro, Max, Team, and Enterprise plans.
- [Team and Enterprise plans](https://support.claude.com/en/collections/9387370-team-and-enterprise-plans): help articles for organization plans.
- [Models overview](https://docs.anthropic.com/en/docs/about-claude/models/overview): the current Claude models and how they compare.
- [Use Claude Code in VS Code](https://code.claude.com/docs/en/vs-code): the VS Code integration. In the course we use VS Code as editor and diff viewer next to the CLI.
- [Claude Code Desktop](https://code.claude.com/docs/en/desktop): the Code area in the Claude desktop app.
- [Claude Desktop help](https://support.claude.com/en/collections/16163169-claude-desktop): downloading and installing the desktop app.

## Section 3: Taking Your First Steps with Claude Code

- [How Claude Code works](https://code.claude.com/docs/en/how-claude-code-works): the agent loop and the built-in tools.
- [Manage sessions](https://code.claude.com/docs/en/sessions): naming, resuming, and continuing conversations with `/resume` and `--continue`.
- [Commands](https://code.claude.com/docs/en/commands): the built-in slash commands.
- [Interactive mode](https://code.claude.com/docs/en/interactive-mode): keyboard shortcuts, including pasting images.
- [Choose a permission mode](https://code.claude.com/docs/en/permission-modes): Manual, Accept edits, Plan, Auto, and bypass mode, and how `Shift+Tab` cycles through them.

## Section 4: Prompt Engineering, Context Engineering, and Choosing Models

- [Best practices for Claude Code](https://code.claude.com/docs/en/best-practices): Anthropic's own guidance on prompting, verification, and the explore, plan, implement, and verify flow.
- [Explore the context window](https://code.claude.com/docs/en/context-window): an interactive look at what fills the context window during a session.
- [How Claude remembers your project](https://code.claude.com/docs/en/memory): `CLAUDE.md`, path-scoped rules, and auto memory.
- [Model configuration](https://code.claude.com/docs/en/model-config): choosing a model, effort levels, and extended thinking.

## Section 5: Understanding Your Codebase and Implementing Features

- [Common workflows](https://code.claude.com/docs/en/common-workflows): exploring a codebase, planning, and implementing features.
- [Create custom subagents](https://code.claude.com/docs/en/sub-agents): how subagents work, including the ad hoc helpers we use in this section.
- [Checkpointing](https://code.claude.com/docs/en/checkpointing): `/rewind` and what checkpoints do and don't track.
- [Manage costs effectively](https://code.claude.com/docs/en/costs): context management, `/compact`, and keeping long sessions under control.

## Section 6: Polishing Your Codebase with Claude Code

- [Common workflows](https://code.claude.com/docs/en/common-workflows): debugging, refactoring, and documentation workflows.

## Section 7: Git, GitHub, and PR Workflows

- [GitHub CLI](https://cli.github.com/): Claude uses `gh` to create issues and pull requests on your behalf.
- [Claude Code GitHub Actions](https://code.claude.com/docs/en/github-actions): installing the GitHub App, `@claude` mentions, and workflow configuration.
- [anthropics/claude-code-action](https://github.com/anthropics/claude-code-action): the official GitHub Action our review workflow uses.
- [Claude GitHub App](https://github.com/apps/claude): the app `/install-github-app` installs on your repository.
- [Code Review](https://code.claude.com/docs/en/code-review): the managed Code Review feature for Team and Enterprise plans.
- [Customize Code Review](https://code.claude.com/docs/en/code-review-customize): how `REVIEW.md` and `CLAUDE.md` guide reviews.

## Section 8: Customizing Claude Code for You and Your Team

- [Settings files and precedence](https://code.claude.com/docs/en/settings): managed, user, project, and local settings, and which one wins.
- [Configure permissions](https://code.claude.com/docs/en/permissions): allow, ask, and deny rules.
- [Extend Claude with skills](https://code.claude.com/docs/en/skills): skill frontmatter, invocation control, and `context: fork`.
- [Output styles](https://code.claude.com/docs/en/output-styles): built-in and custom output styles.
- [Create custom subagents](https://code.claude.com/docs/en/sub-agents): configured subagents in `.claude/agents`, like our `test-writer`.
- [Plugins overview](https://code.claude.com/docs/en/plugins/overview): when a plugin makes sense.
- [Create a Claude Code plugin](https://code.claude.com/docs/en/plugins/create): bundling an existing `.claude` setup into a plugin.

## Section 9: Automating, Integrating, and Running Claude Code Unattended

- [Automate actions with hooks](https://code.claude.com/docs/en/hooks-guide): the hooks guide.
- [Hooks reference](https://code.claude.com/docs/en/hooks): hook events, input and output formats, and exit codes.
- [Connect Claude Code to tools via MCP](https://code.claude.com/docs/en/mcp): adding MCP servers and the project-scoped `.mcp.json` file.
- [Microsoft Learn MCP server](https://learn.microsoft.com/en-us/training/support/mcp): the public MCP server we connect to in this section.
- [Model Context Protocol](https://modelcontextprotocol.io/): the official MCP specification and documentation.
- [Custom connectors using remote MCP](https://support.claude.com/en/articles/11175166-get-started-with-custom-connectors-using-remote-mcp): adding account-managed connectors on Claude.ai.
- [Run Claude Code programmatically](https://code.claude.com/docs/en/headless): headless mode with `claude -p`.
- [CLI reference](https://code.claude.com/docs/en/cli-reference): all CLI flags, including the output formats we use for scripting.
- [Claude Code GitHub Actions](https://code.claude.com/docs/en/github-actions): running Claude Code in your CI/CD pipeline.

## Section 10: Orchestrating Multiple Agents in Claude Code

- [Run agents in parallel](https://code.claude.com/docs/en/agents): the multi-agent options side by side.
- [Create custom subagents](https://code.claude.com/docs/en/sub-agents): background subagents, nested delegation, and worktree isolation.
- [Run parallel sessions with worktrees](https://code.claude.com/docs/en/worktrees): worktrees, `.worktreeinclude`, and cleanup.
- [Manage multiple agents with agent view](https://code.claude.com/docs/en/agent-view): supervising independent sessions with `claude agents`.
- [Orchestrate teams of Claude Code sessions](https://code.claude.com/docs/en/agent-teams): agent teams, which we mention but don't demo.
- [Orchestrate subagents at scale with dynamic workflows](https://code.claude.com/docs/en/workflows): dynamic workflows, which we also mention but don't demo.
