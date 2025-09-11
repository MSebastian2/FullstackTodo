using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Day2Afternoon.Infrastructure.Persistence;
using Day2Afternoon.Application.Models;
using Day2Afternoon.Api.Dtos;
using Day2Afternoon.Infrastructure.Auth;
using Day2Afternoon.Application.Abstractions;

namespace Day2Afternoon.Api.Endpoints
{
    public static class TodoEndpoints
    {
        public static void MapTodoEndpoints(this WebApplication app)
        {
            // GET /todos (current user's todos)
            app.MapGet("/todos", async (ApplicationDbContext db, System.Security.Claims.ClaimsPrincipal principal) =>
            {
                var userId = AuthHelpers.GetUserId(principal);
                if (userId is null) return Results.Unauthorized();

                var items = await db.Todos
                    .Where(t => t.UserId == userId.Value)
                    .OrderByDescending(t => t.CreatedDate)
                    .ToListAsync();

                return Results.Ok(items);
            }).RequireAuthorization();

            // POST /todos (create for current user)
            app.MapPost("/todos", async ([FromBody] CreateTodoDto dto, ITodoRepository repo, System.Security.Claims.ClaimsPrincipal principal) =>
            {
                var userId = AuthHelpers.GetUserId(principal);
                if (userId is null) return Results.Unauthorized();

                var todo = new Todo
                {
                    Title = dto.Title?.Trim() ?? string.Empty,
                    IsComplete = false,
                    CreatedDate = DateTime.UtcNow,
                    UserId = userId.Value
                };

                var validation = new List<ValidationResult>();
                if (!Validator.TryValidateObject(todo, new ValidationContext(todo), validation, true))
                    return Results.BadRequest(validation);

                var created = await repo.CreateAsync(todo);
                return Results.Created($"/todos/{created.Id}", created);
            }).RequireAuthorization();

            // PUT /todos/{id}
            app.MapPut("/todos/{id:int}", async (int id, [FromBody] UpdateTodoDto dto, ITodoRepository repo, System.Security.Claims.ClaimsPrincipal principal) =>
            {
                var userId = AuthHelpers.GetUserId(principal);
                if (userId is null) return Results.Unauthorized();

                var existing = await repo.GetByIdAsync(id);
                if (existing is null || existing.UserId != userId) return Results.NotFound();

                if (dto.IsComplete.HasValue) existing.IsComplete = dto.IsComplete.Value;

                await repo.UpdateAsync(existing);
                return Results.Ok(existing);
            }).RequireAuthorization();

            // DELETE /todos/{id}
            app.MapDelete("/todos/{id:int}", async (int id, ITodoRepository repo, System.Security.Claims.ClaimsPrincipal principal) =>
            {
                var userId = AuthHelpers.GetUserId(principal);
                if (userId is null) return Results.Unauthorized();

                var existing = await repo.GetByIdAsync(id);
                if (existing is null || existing.UserId != userId) return Results.NotFound();

                await repo.DeleteAsync(id);
                return Results.NoContent();
            }).RequireAuthorization();
        }
    }
}
