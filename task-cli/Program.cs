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
                // Filtered List: done | in-progress | todo
                throw new NotImplementedException();
            case "mark-done":
                throw new NotImplementedException();
            case "mark-in-progress":
                throw new NotImplementedException();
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