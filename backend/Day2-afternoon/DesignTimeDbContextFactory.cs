using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Day2_afternoon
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
