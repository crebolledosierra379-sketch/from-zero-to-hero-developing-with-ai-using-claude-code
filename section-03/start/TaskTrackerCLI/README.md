# TaskTrackerCLI

A tiny .NET 10 console task tracker
## Run

```powershell
dotnet run -- add "Buy milk"
dotnet run -- list
dotnet run -- complete 1
dotnet run -- remove 1
```

Tasks are persisted to `tasks.json` next to the binary.
