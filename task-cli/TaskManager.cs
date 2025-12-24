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
        Console.WriteLine($"Task added successfully (ID: {id})");
    }

    public void RemoveTask(string rawId)
    {
        if (!int.TryParse(rawId, out var id))
        {
            Console.WriteLine($"'Id' must be an integer and was: {rawId}");
            return;
        }
        
        for (var i = 0; i < tasks.Count; ++i)
        {
            if (tasks[i].Id == id)
            {
                tasks.RemoveAt(i);
                SaveTasks();
                return;
            }
        }

        Console.WriteLine($"Could not find element with id: {id}");
    }

    public void UpdateTask(string rawId, string description)
    {
        if (!int.TryParse(rawId, out var id))
        {
            Console.WriteLine($"'Id' must be an integer and was: {rawId}");
            return;
        }

        var taskIndex = tasks.FindIndex(it => it.Id == id);
        if (taskIndex == -1)
        {
            Console.WriteLine($"Could not find task with id {id}");
            return;
        }
        var updatedTask = tasks[taskIndex] with { Description = description };
        tasks.RemoveAt(taskIndex);
        tasks.Insert(taskIndex, updatedTask);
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