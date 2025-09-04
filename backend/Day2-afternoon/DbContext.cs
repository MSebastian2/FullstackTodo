using Microsoft.EntityFrameworkCore;

namespace Day2_afternoon
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Todo> Todos { get; set; } = default!;
        public DbSet<User> Users { get; set; } = default!;
    }
}
