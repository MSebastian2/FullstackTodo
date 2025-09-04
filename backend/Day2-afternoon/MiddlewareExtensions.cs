using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;            // <-- needed for .Migrate()
using Microsoft.Extensions.DependencyInjection; // for CreateScope()/GetRequiredService()

namespace Day2_afternoon
{
    public static class MiddlewareExtensions
    {
        public static WebApplication UseAppMiddleware(this WebApplication app)
        {
            app.Use(async (ctx, next) =>
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {ctx.Request.Method} {ctx.Request.Path}");
                await next();
            });

            app.UseCors("AllowFrontend");
            app.UseAuthentication();
            app.UseAuthorization();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Auto-migrate DB at startup
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Database.Migrate();
            }

            return app;
        }
    }
}
