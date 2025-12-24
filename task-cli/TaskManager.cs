using System.Text.Json;

namespace task_cli;

public class TaskManager
{
    private string filePath;
    private List<Task> tasks;

    public TaskManager(string path)
    {
        filePath = $"{path}tasks.json";
        if (File.Exists(filePath))
        {
            tasks = ReadFile();
        } else {
            tasks = [];
        }
    }

    public List<Task> ReadFile()
    {
        var rawJson = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<Task>>(rawJson) ?? [];
    }

    public void SaveTasks()
    {
        var json = JsonSerializer.Serialize(tasks);
        File.WriteAllText(filePath, json);
    }

    public void AddTask(string description)
    {
        var id = 0;
        while (tasks.Any(it => it.Id == id))
        {
            ++id;
        }

        tasks.Add(new Task(id, description, TaskState.Todo, DateTime.Now, DateTime.Now));
        SaveTasks();
    }

    public void ListAll()
    {
        Console.WriteLine("Tasks: ");
        foreach (var task in tasks)
        {
            Console.WriteLine(task.Format());
        }
    }
}