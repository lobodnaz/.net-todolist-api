namespace ToDoList.API.Contracts
{
    public record TaskResponse(
        Guid Id,
        string Title,
        string? Description,
        bool IsCompleted,
        DateTime LastTimeModified);

    public record PaginatedTasksResponse(
        List<TaskResponse> Items,
        int TotalCount);
}
