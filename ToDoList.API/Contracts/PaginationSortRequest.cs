namespace ToDoList.API.Contracts
{
    public record PaginationSortRequest(
        int Page,
        int PageSize,
        string SortBy,
        string SortOrder,
        string? SearchedText);
}
