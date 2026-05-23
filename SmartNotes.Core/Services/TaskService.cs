using SmartNotes.Core.Entities;
using SmartNotes.Core.Interfaces;

namespace SmartNotes.Core.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repo;

        public TaskService(ITaskRepository repo)
        {
            _repo = repo;
        }

        public Task<List<TaskItem>> GetAllAsync() => _repo.GetAllAsync();

        public Task<TaskItem?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

        public Task<TaskItem> CreateAsync(TaskItem task)
        {
            task.CreatedAt = DateTime.UtcNow;
            task.UpdatedAt = DateTime.UtcNow;
            return _repo.CreateAsync(task);
        }

        public async Task<TaskItem?> UpdateAsync(int id, TaskItem task)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return null;

            existing.Title = task.Title;
            existing.Description = task.Description;
            existing.Priority = task.Priority;
            existing.DueDate = task.DueDate;
            existing.UpdatedAt = DateTime.UtcNow;

            return await _repo.UpdateAsync(existing);
        }

        public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);

        public async Task<bool> ToggleCompleteAsync(int id)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null) return false;

            task.IsCompleted = !task.IsCompleted;
            task.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(task);
            return true;
        }

        public async Task<bool> UpdatePriorityAsync(int id, Core.Enums.Priority priority)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null) return false;

            task.Priority = priority;
            task.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(task);
            return true;
        }
    }
}