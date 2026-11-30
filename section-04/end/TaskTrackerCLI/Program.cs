using TaskTrackerCLI;

if (args.Length == 0)
{
    PrintHelp();
    return 0;
}

var tasks = TaskStore.Load();
var command = args[0].ToLowerInvariant();

switch (command)
{
    case "add":
        if (args.Length < 2)
        {
            Console.WriteLine("Usage: add <title>");
            return 1;
        }
        var title = string.Join(' ', args.Skip(1));
        var nextId = tasks.Count == 0 ? 1 : tasks.Max(t => t.Id) + 1;
        tasks.Add(new TaskItem(nextId, title, false));
        TaskStore.Save(tasks);
        Console.WriteLine($"Added task #{nextId}: {title}");
        break;

    case "list":
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet. Add one with: add <title>");
            break;
        }
        foreach (var task in tasks)
        {
            var marker = task.IsComplete ? "[x]" : "[ ]";
            Console.WriteLine($"{marker} #{task.Id} {task.Title}");
        }
        break;

    case "count":
        var openCount = tasks.Count(t => !t.IsComplete);
        Console.WriteLine($"Open tasks: {openCount}");
        break;

    case "complete":
        if (args.Length < 2 || !int.TryParse(args[1], out var completeId))
        {
            Console.WriteLine("Usage: complete <id>");
            return 1;
        }
        var toComplete = tasks.FirstOrDefault(t => t.Id == completeId);
        if (toComplete is null)
        {
            Console.WriteLine($"Task #{completeId} not found.");
            return 1;
        }
        tasks.Remove(toComplete);
        tasks.Add(toComplete with { IsComplete = true });
        TaskStore.Save(tasks);
        Console.WriteLine($"Completed task #{completeId}.");
        break;

    case "remove":
        if (args.Length < 2 || !int.TryParse(args[1], out var removeId))
        {
            Console.WriteLine("Usage: remove <id>");
            return 1;
        }
        var toRemove = tasks.FirstOrDefault(t => t.Id == removeId);
        if (toRemove is null)
        {
            Console.WriteLine($"Task #{removeId} not found.");
            return 1;
        }
        tasks.Remove(toRemove);
        TaskStore.Save(tasks);
        Console.WriteLine($"Removed task #{removeId}.");
        break;

    case "help":
    case "--help":
    case "-h":
        PrintHelp();
        break;

    default:
        Console.WriteLine($"Unknown command: {command}");
        PrintHelp();
        return 1;
}

return 0;

static void PrintHelp()
{
    Console.WriteLine("TaskTrackerCLI - a tiny task tracker");
    Console.WriteLine();
    Console.WriteLine("Commands:");
    Console.WriteLine("  add <title>      Add a new task");
    Console.WriteLine("  list             List all tasks");
    Console.WriteLine("  count            Count open tasks");
    Console.WriteLine("  complete <id>    Mark a task as complete");
    Console.WriteLine("  remove <id>      Remove a task");
    Console.WriteLine("  help             Show this help");
}
