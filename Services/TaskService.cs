using MongoDB.Driver;
using TodoApp.API.Models;

namespace TodoApp.API.Services
{
    public class TaskService
    {
        private readonly IMongoCollection<TaskItem> _tasks;

        public TaskService(IConfiguration config)
        {
            var client = new MongoClient("mongodb://localhost:27017");
            var database = client.GetDatabase("TodoAppDB");
            _tasks = database.GetCollection<TaskItem>("Tasks");
        }

        public async Task<List<TaskItem>> GetAsync() =>
            await _tasks.Find(_ => true).ToListAsync();

        public async Task CreateAsync(TaskItem task) =>
            await _tasks.InsertOneAsync(task);

        public async Task UpdateAsync(string id, TaskItem task) =>
            await _tasks.ReplaceOneAsync(x => x.Id == id, task);

        public async Task RemoveAsync(string id) =>
            await _tasks.DeleteOneAsync(x => x.Id == id);
    }
}
