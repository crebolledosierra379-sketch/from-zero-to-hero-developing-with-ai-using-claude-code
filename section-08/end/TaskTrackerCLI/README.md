# TaskTrackerCLI

A tiny .NET 10 console task tracker
## Run

```powershell
dotnet run -- add "Buy milk"
dotnet run -- list
dotnet run -- count
dotnet run -- complete 1
dotnet run -- remove 1
```

`count` reports how many tasks are still incomplete; completed tasks are not included in the total.

Tasks are persisted to `tasks.json` next to the binary.
