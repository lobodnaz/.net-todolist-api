using ToDoList.Core.Models;
using ToDoList.Shared.Models;

namespace ToDoList.DataAccess.Repositories
{
    public interface ITasksRepository
    {
        Task<Guid> Create(TaskItem taskItem);
        Task<Guid> Delete(Guid id);
        Task<PaginatedResult<TaskItem>> GetAll(int page, int pageSize, string sortBy, string sortOrder, string? searchedText);
        Task<Guid> Update(Guid id, string title, string? description, bool isCompleted, DateTime timeModified);
        Task<Guid> UpdateStatus(Guid id, DateTime timeModified);
    }
}