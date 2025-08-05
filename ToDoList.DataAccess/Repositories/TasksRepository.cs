using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ToDoList.Core.Models;
using ToDoList.DataAccess.Database;
using ToDoList.DataAccess.Entities;
using ToDoList.Shared;
using ToDoList.Shared.Models;

namespace ToDoList.DataAccess.Repositories
{
    public class TasksRepository : ITasksRepository
    {
        private readonly ToDoListDbContext _dbContext;

        public TasksRepository(ToDoListDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PaginatedResult<TaskItem>> GetAll(int page, int pageSize, string sortBy, string sortOrder, string? searchedText)
        {

            var query = _dbContext.Tasks.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchedText))
            {
                string loweredSearchText = searchedText.ToLower();
                query = query.Where(t =>
                    t.Title.ToLower().Contains(loweredSearchText) ||
                    (t.Description != null && t.Description.ToLower().Contains(loweredSearchText))
                );
            }

            query = (sortBy.ToLower(), sortOrder.ToLower()) switch
            {
                ("date", "asc") => query.OrderBy(t => t.LastTimeModified),
                ("date", "desc") => query.OrderByDescending(t => t.LastTimeModified),
                ("title", "asc") => query.OrderBy(t => t.Title),
                ("title", "desc") => query.OrderByDescending(t => t.Title),
                ("completion", "asc") => query.OrderBy(t => t.IsCompleted),
                ("completion", "desc") => query.OrderByDescending(t => t.IsCompleted),
                _ => query.OrderBy(t => t.LastTimeModified)
            };

            int totalCount = await query.CountAsync();
            var taskEntities = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var tasks = taskEntities
                .Select(t => TaskItem.Create(t.Id, t.Title, t.Description, t.IsCompleted, t.LastTimeModified).TaskItem)
                .ToList();


            var response = new PaginatedResult<TaskItem> { Items = tasks, TotalCount = totalCount };

            return response;
        }

        public async Task<Guid> Create(TaskItem taskItem)
        {
            var taskEntity = new TaskEntity
            {
                Id = taskItem.Id,
                Title = taskItem.Title,
                Description = taskItem.Description,
                IsCompleted = taskItem.IsCompleted,
                LastTimeModified = taskItem.LastTimeModified,
            };

            await _dbContext.Tasks.AddAsync(taskEntity);
            await _dbContext.SaveChangesAsync();

            return taskEntity.Id;
        }

        public async Task<Guid> Update(Guid id, string title, string? description, bool isCompleted, DateTime timeModified)
        {
            await _dbContext.Tasks
                .Where(t => t.Id == id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(t => t.Title, t => title)
                    .SetProperty(t => t.Description, t => description)
                    .SetProperty(t => t.IsCompleted, t => isCompleted)
                    .SetProperty(t => t.LastTimeModified, t => timeModified));

            return id;
        }

        public async Task<Guid> UpdateStatus(Guid id , DateTime timeModified)
        {
            await _dbContext.Tasks
                .Where(t => t.Id == id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(t => t.IsCompleted, t => !t.IsCompleted)
                    .SetProperty(t=> t.LastTimeModified, t=> timeModified));

            return id;
        }

        public async Task<Guid> Delete(Guid id)
        {
            await _dbContext.Tasks
                .Where(t => t.Id == id)
                .ExecuteDeleteAsync();

            return id;
        }
    }
}
