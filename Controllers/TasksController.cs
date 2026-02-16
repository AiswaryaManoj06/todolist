using Microsoft.AspNetCore.Mvc;
using TodoApp.API.Models;
using TodoApp.API.Services;

namespace TodoApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly TaskService _taskService;

        public TasksController(TaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<List<TaskItem>> Get() =>
            await _taskService.GetAsync();

        [HttpPost]
        public async Task<IActionResult> Post(TaskItem task)
        {
            await _taskService.CreateAsync(task);
            return Ok(task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, TaskItem task)
        {
            await _taskService.UpdateAsync(id, task);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _taskService.RemoveAsync(id);
            return NoContent();
        }
    }
}
