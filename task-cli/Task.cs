namespace task_cli;

public record Task(
    int Id,
    string Description,
    TaskState Status,
    DateTime CreatedAt,
    DateTime UpdatedAt
) {
    public string Format()
    {
        return $"{Id} \'{Description}\' {Status.Format()}";
    }
}