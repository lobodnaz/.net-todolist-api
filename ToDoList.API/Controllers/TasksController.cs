using Microsoft.AspNetCore.Mvc;
using ToDoList.API.Contracts;
using ToDoList.Application.Services;
using ToDoList.Core.Models;

namespace ToDoList.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITasksService _tasksService;

        public TasksController(ITasksService tasksService)
        {
            _tasksService = tasksService;
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedTasksResponse>> GetAllTasks([FromQuery] PaginationSortRequest request)
        {
            var paginatedTasks = await _tasksService.GetTasks(request.Page, request.PageSize, request.SortBy, request.SortOrder, request.SearchedText);

            if (paginatedTasks.Items == null || !paginatedTasks.Items.Any())
                return NoContent();

            var responseItems = paginatedTasks.Items.Select(t => new TaskResponse(t.Id, t.Title, t.Description, t.IsCompleted, t.LastTimeModified))
                .ToList();
            var response = new PaginatedTasksResponse(responseItems, paginatedTasks.TotalCount);

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> CreateTask([FromBody] TaskRequest request)
        {
            var (task, error) = TaskItem.Create(
                Guid.NewGuid(),
                request.Title,
                request.Description,
                false,
                DateTime.Now);

            if (!string.IsNullOrEmpty(error))
                return BadRequest(error);

            var taskId = await _tasksService.CreateTask(task);

            return StatusCode(201, taskId);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Guid>> UpdateTask(Guid id, [FromBody] TaskRequest request)
        {
            string error = TaskItem.Validate(request.Title, request.Description);
            if (!string.IsNullOrEmpty(error))
                return BadRequest(error);

            var taskId = await _tasksService.UpdateTask(id, request.Title, request.Description, false, DateTime.Now);

            return Ok(taskId);
        }

        [HttpPatch("{id:guid}")]
        public async Task<ActionResult<Guid>> UpdateTaskStatus(Guid id)
        {
            var taskId = await _tasksService.UpdateTaskStatus(id, DateTime.Now);

            return Ok(taskId);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<Guid>> DeleteTask(Guid id)
        {
            var taskId = await _tasksService.DeleteTask(id);

            return Ok(taskId);
        }
    }
}
