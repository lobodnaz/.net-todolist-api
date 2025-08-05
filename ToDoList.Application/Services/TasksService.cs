using ToDoList.Core.Models;
using ToDoList.DataAccess.Repositories;
using ToDoList.Shared.Models;

namespace ToDoList.Application.Services
{
    public class TasksService : ITasksService
    {
        private readonly ITasksRepository _tasksRepository;

        public TasksService(ITasksRepository tasksRepository)
        {
            _tasksRepository = tasksRepository;
        }

        public async Task<PaginatedResult<TaskItem>> GetTasks(int page, int pageSize, string sortBy, string sortOtrder, string? searchedText)
        {
            return await _tasksRepository.GetAll(page, pageSize, sortBy, sortOtrder, searchedText);
        }

        public async Task<Guid> CreateTask(TaskItem taskItem)
        {
            return await _tasksRepository.Create(taskItem);
        }

        public async Task<Guid> UpdateTask(Guid id, string title, string? description, bool isCompleted, DateTime timeModified)
        {
            return await _tasksRepository.Update(id, title, description, isCompleted, timeModified);
        }

        public async Task<Guid> UpdateTaskStatus(Guid id, DateTime timeModified)
        {
            return await _tasksRepository.UpdateStatus(id, timeModified);
        }

        public async Task<Guid> DeleteTask(Guid id)
        {
            return await _tasksRepository.Delete(id);
        }
    }
}
