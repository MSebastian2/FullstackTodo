using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

using Day2Afternoon.Infrastructure.Persistence;
using Day2Afternoon.Infrastructure.Auth;
using Day2Afternoon.Application.Models;
using Day2Afternoon.Api.Dtos;

// resolve the 'User' type explicitly to avoid collisions
using DomainUser = Day2Afternoon.Application.Models.User;

namespace Day2Afternoon.Api.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this WebApplication app)
        {
            app.MapPost("/auth/register", async (
                [FromBody] LoginDto dto,
                ApplicationDbContext db,
                IOptions<JwtOptions> jwtOpt) =>
            {
                if (dto is null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                    return Results.BadRequest("Email and password are required.");

                var email = dto.Email.Trim().ToLowerInvariant();
                var exists = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
                if (exists is not null) return Results.Conflict("Email already registered.");

                var user = new DomainUser
                {
                    Email = email,
                    PasswordHash = AuthHelpers.HashPassword(dto.Password)
                };

                db.Users.Add(user);
                await db.SaveChangesAsync();

                var token = AuthHelpers.CreateJwt(user.Id, user.Email, jwtOpt.Value.Issuer, jwtOpt.Value.Key);
                return Results.Ok(new { token, email = user.Email, id = user.Id });
            });

            app.MapPost("/auth/login", async (
                [FromBody] LoginDto dto,
                ApplicationDbContext db,
                IOptions<JwtOptions> jwtOpt) =>
            {
                if (dto is null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                    return Results.BadRequest("Email and password are required.");

                var email = dto.Email.Trim().ToLowerInvariant();
                var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
                if (user is null || !AuthHelpers.VerifyPassword(dto.Password, user.PasswordHash))
                    return Results.Unauthorized();

                var token = AuthHelpers.CreateJwt(user.Id, user.Email, jwtOpt.Value.Issuer, jwtOpt.Value.Key);
                return Results.Ok(new { token, email = user.Email, id = user.Id });
            });
        }
    }
}
