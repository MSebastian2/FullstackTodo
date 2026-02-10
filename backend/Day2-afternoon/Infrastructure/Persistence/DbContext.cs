using Microsoft.EntityFrameworkCore;

using Day2Afternoon.Application.Models;

namespace Day2Afternoon.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Todo> Todos { get; set; } = default!;
        public DbSet<User> Users { get; set; } = default!;
    }
}
