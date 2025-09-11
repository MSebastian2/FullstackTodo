using Microsoft.EntityFrameworkCore;

using Day2Afternoon.Application.Models;
using Day2Afternoon.Application.Abstractions;
using Day2Afternoon.Infrastructure.Persistence;

namespace Day2Afternoon.Infrastructure.Persistence.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly ApplicationDbContext _db;

        public TodoRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Todo>> GetAllAsync()
        {
            // NOTE: endpoints filter by UserId; this returns all
            return await _db.Todos.AsNoTracking()
                                  .OrderByDescending(t => t.CreatedDate)
                                  .ToListAsync();
        }

        public async Task<Todo?> GetByIdAsync(int id)
        {
            return await _db.Todos.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Todo> CreateAsync(Todo todo)
        {
            _db.Todos.Add(todo);
            await _db.SaveChangesAsync();
            return todo;
        }

        public async Task<Todo> UpdateAsync(Todo todo)
        {
            _db.Todos.Update(todo);
            await _db.SaveChangesAsync();
            return todo;
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _db.Todos.FirstOrDefaultAsync(t => t.Id == id);
            if (existing is not null)
            {
                _db.Todos.Remove(existing);
                await _db.SaveChangesAsync();
            }
        }
    }
}
