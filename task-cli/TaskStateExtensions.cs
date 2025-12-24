namespace task_cli;

public static class TaskStateExtensions
{
    public static string Format(this TaskState status) =>
        status switch
        {
            TaskState.Todo => "Todo",
            TaskState.InProgress => "In-Progress",
            TaskState.Done => "Done",
            _ => "Invalid Status"
        };
}