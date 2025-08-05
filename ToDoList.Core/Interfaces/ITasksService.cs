using ToDoList.Core.Models;
using ToDoList.Shared.Models;

namespace ToDoList.Application.Services
{
    public interface ITasksService
    {
        Task<Guid> CreateTask(TaskItem taskItem);
        Task<Guid> DeleteTask(Guid id);
        Task<PaginatedResult<TaskItem>> GetTasks(int page, int pageSize, string sortBy, string sortOtrder, string? searchedText);
        Task<Guid> UpdateTask(Guid id, string title, string? description, bool isCompleted, DateTime timeModified);
        Task<Guid> UpdateTaskStatus(Guid id, DateTime timeModified);
    }
}