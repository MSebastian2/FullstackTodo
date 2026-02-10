using System.Collections.Generic;
using System.Threading.Tasks;

using Day2Afternoon.Application.Models;

namespace Day2Afternoon.Application.Abstractions
{
    public interface ITodoRepository
    {
        Task<IEnumerable<Todo>> GetAllAsync();
        Task<Todo?> GetByIdAsync(int id);
        Task<Todo> CreateAsync(Todo todo);
        Task<Todo> UpdateAsync(Todo todo);
        Task DeleteAsync(int id);
    }
}
