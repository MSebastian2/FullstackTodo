using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

using Day2Afternoon.Infrastructure.Persistence;

namespace Day2Afternoon.Infrastructure
{
    // Enables `dotnet ef migrations add ...` at design-time.
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlite("Data Source=todos.db"); // same as Program.cs
            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
