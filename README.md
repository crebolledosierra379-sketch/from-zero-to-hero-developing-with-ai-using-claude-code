# From Zero To Hero: Developing with AI Using Claude Code

Starter files and fully finished sample solutions for my "From Zero To Hero: Developing with AI Using Claude Code" course.

To get started, [read the setup guide in SETUP.md](SETUP.md), in the root folder. It walks you through the tools you need, how the section folders are organized, and how to get both demo projects running locally. It also explains what you need to prepare before the GitHub part of the course.

A quick word on the codebases:

- **TaskTrackerCLI**: a tiny .NET console app that stores tasks in a JSON file. We use it in the first hands-on section to learn how Claude Code works, without a larger codebase getting in the way.
- **OrderManager.API**: the ASP.NET Core Web API, backed by EF Core and SQLite, that we use for the rest of the course. We get to know it, build features, test, debug, refactor, commit, review, and then customize, automate, and orchestrate Claude Code around it. It starts out with a few deliberate bugs and smells, so don't be surprised when you find them: we fix them along the way.

Every section with demos has a `start` and an `end` folder. The `end` folder of one section is the `start` folder of the next, so you can jump in wherever you like.

## Learning materials

Next to the code, this repository contains a few files to support you while you follow the course:

- [URLS.md](URLS.md): every link I refer to in the course, grouped per section, so you don't have to type them out ;-)
- [PROMPTS.md](PROMPTS.md): every prompt I send to Claude Code, grouped per section and clip, so you can try them on your own copy of the demos.
- [GLOSSARY.md](GLOSSARY.md): the terms we explain in the course, in alphabetical order, with the section that introduces each one.
- [DIAGRAMS.md](DIAGRAMS.md): the diagrams I use in the course, grouped per section, and how to open them.

And most of all: enjoy the course!

Kevin.
