using TodoApp.API.Models;

namespace TodoApp.API.Services
{
    public class TaskService
    {
        private static readonly List<TaskItem> _tasks = new List<TaskItem>();

        public TaskService()
        {
            // Constructor no longer needs IConfiguration as we are in-memory
        }

        public async Task<List<TaskItem>> GetAsync() =>
            await Task.FromResult(_tasks);

        public async Task CreateAsync(TaskItem task)
        {
            task.Id = Guid.NewGuid().ToString();
            _tasks.Add(task);
            await Task.CompletedTask;
        }

        public async Task UpdateAsync(string id, TaskItem task)
        {
            var index = _tasks.FindIndex(x => x.Id == id);
            if (index != -1)
            {
                task.Id = id; // Ensure ID remains consistent
                _tasks[index] = task;
            }
            await Task.CompletedTask;
        }

        public async Task RemoveAsync(string id)
        {
            var task = _tasks.FirstOrDefault(x => x.Id == id);
            if (task != null)
            {
                _tasks.Remove(task);
            }
            await Task.CompletedTask;
        }
    }
}
