using Microsoft.EntityFrameworkCore;
using SmartNotes.Core.Entities;
using SmartNotes.Core.Interfaces;
using SmartNotes.Infra.Data;

namespace SmartNotes.Infra.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _db;

        public TaskRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<List<TaskItem>> GetAllAsync() =>
            _db.Tasks.OrderByDescending(t => t.CreatedAt).ToListAsync();

        public Task<TaskItem?> GetByIdAsync(int id) =>
            _db.Tasks.FirstOrDefaultAsync(t => t.Id == id);

        public async Task<TaskItem> CreateAsync(TaskItem task)
        {
            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();
            return task;
        }

        public async Task<TaskItem?> UpdateAsync(TaskItem task)
        {
            _db.Tasks.Update(task);
            await _db.SaveChangesAsync();
            return task;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task == null) return false;
            _db.Tasks.Remove(task);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}