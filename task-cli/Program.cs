using task_cli;

var taskManager = new TaskManager("/home/rudi/Projects/task-cli/");

switch (args.Length)
{
    case 0:
        Utils.PrintHelp();
        break;
    case 1:
        switch (args[0])
        {
            case "list":
                taskManager.ListAll();
                break;
            default: 
                Utils.PrintHelp();
                break;
        }

        break;
    case 2:
        switch (args[0])
        {
            case "add":
                taskManager.AddTask(args[1]);
                break;
            case "remove":
                taskManager.RemoveTask(args[1]);
                break;
            case "list":
                switch (args[1])
                {
                    case "done":
                        taskManager.ListFiltered(TaskState.Done);
                        break;
                    case "todo":
                        taskManager.ListFiltered(TaskState.Todo);
                        break;
                    case "in-progress":
                        taskManager.ListFiltered(TaskState.InProgress);
                        break;
                    default: 
                        Console.WriteLine("Invalid state. (done, todo, in-progress)");
                        break;
                }

                break;
            case "mark-done":
                taskManager.UpdateTask(args[1], TaskState.Done);
                break;
            case "mark-in-progress":
                taskManager.UpdateTask(args[1], TaskState.InProgress);
                break;
            default:
                Utils.PrintHelp();
                break;
        }

        break;
    case 3 when args[0] == "update":
        taskManager.UpdateTask(args[1], args[2]);
        break;
    default:
        Utils.PrintHelp();
        break;
}