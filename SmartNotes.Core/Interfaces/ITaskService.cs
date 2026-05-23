using SmartNotes.Core.Entities;

namespace SmartNotes.Core.Interfaces
{
    public interface ITaskService
    {
        Task<List<TaskItem>> GetAllAsync();
        Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem> CreateAsync(TaskItem task);
        Task<TaskItem?> UpdateAsync(int id, TaskItem task);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleCompleteAsync(int id);
        Task<bool> UpdatePriorityAsync(int id, Core.Enums.Priority priority);
    }
}