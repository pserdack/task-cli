using task_cli;

switch (args.Length)
{
    case 0:
        Utils.PrintHelp();
        return;
    case 1:
        switch (args[0])
        {
            case "list": 
                throw new NotImplementedException();
            default: 
                Utils.PrintHelp();
                break;
        }

        break;
    case 2:
        switch (args[0])
        {
            case "add":
                throw new NotImplementedException();
            case "remove":
                throw new NotImplementedException();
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
        throw new NotImplementedException();
    default:
        Utils.PrintHelp();
        break;
}