namespace ToDoList.API.Contracts
{
    public record TaskRequest(
        string Title,
        string? Description);
}
