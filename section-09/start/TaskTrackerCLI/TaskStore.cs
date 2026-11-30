using System.Text.Json;

namespace TaskTrackerCLI;

public record TaskItem(int Id, string Title, bool IsComplete);

public static class TaskStore
{
    private static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "tasks.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public static List<TaskItem> Load()
    {
        if (!File.Exists(FilePath))
        {
            return new List<TaskItem>();
        }

        var json = File.ReadAllText(FilePath);
        return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
    }

    public static void Save(List<TaskItem> tasks)
    {
        var json = JsonSerializer.Serialize(tasks, JsonOptions);
        File.WriteAllText(FilePath, json);
    }
}
