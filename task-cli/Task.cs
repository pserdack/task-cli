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
        return $"{Id,3}|{CreatedAt:yyyy-MM-dd HH:mm:sszz}|{UpdatedAt:yyyy-MM-dd HH:mm:sszz}|{Status.Format(),11}|\'{Description}\'";
    }
}