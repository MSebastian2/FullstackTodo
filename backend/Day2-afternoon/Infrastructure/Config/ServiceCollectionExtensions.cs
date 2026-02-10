using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

using System.Text;
using System.IdentityModel.Tokens.Jwt; // for JwtRegisteredClaimNames

using Day2Afternoon.Infrastructure.Auth;
using Day2Afternoon.Infrastructure.Persistence.Repositories;
using Day2Afternoon.Application.Abstractions;
using Day2Afternoon.Infrastructure.Persistence;
using Day2Afternoon.Infrastructure;

namespace Day2Afternoon.Infrastructure.Config
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAppServices(this IServiceCollection services, IConfiguration config)
        {
            // --- DB Context ---
            services.AddDbContext<ApplicationDbContext>(opt =>
                opt.UseSqlite("Data Source=todos.db"));

            // --- CORS ---
            const string cors = "AllowFrontend";
            services.AddCors(options =>
            {
                options.AddPolicy(cors, p =>
                    p.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
                     .AllowAnyHeader()
                     .AllowAnyMethod());
            });

            // --- Bind JwtOptions for endpoints (IOptions<JwtOptions>) ---
            services.Configure<JwtOptions>(config.GetSection("Jwt"));

            // --- Read key & issuer for JWT bearer ---
            var jwtKey = config["Jwt:Key"] ?? "";
            var jwtIssuer = config["Jwt:Issuer"] ?? "todo-api";

            // Fail early if key missing or too short
            var keyBytes = Encoding.UTF8.GetBytes(jwtKey);
            if (keyBytes.Length < 32)
                throw new InvalidOperationException($"Jwt:Key is missing or too short ({keyBytes.Length} bytes). Use >= 32 bytes.");

            Console.WriteLine($"[JWT] issuer={jwtIssuer}, keyBytes={keyBytes.Length}");

            // --- JWT Authentication ---
            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(o =>
                {
                    o.MapInboundClaims = false;

                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtIssuer,

                        ValidateAudience = false,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,

                        NameClaimType = JwtRegisteredClaimNames.Sub,
                        RoleClaimType = "role"
                    };

                    // Diagnostics for JWT auth events
                    o.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = ctx =>
                        {
                            var hasAuth = ctx.Request.Headers.Authorization.ToString().StartsWith("Bearer ");
                            Console.WriteLine($"[JWT] OnMessageReceived hasAuthHeader={hasAuth}");
                            return Task.CompletedTask;
                        },
                        OnTokenValidated = ctx =>
                        {
                            if (ctx.SecurityToken is JwtSecurityToken jwt)
                            {
                                Console.WriteLine($"[JWT] Validated iss={jwt.Issuer} exp={jwt.ValidTo:O} alg={jwt.Header.Alg}");
                            }
                            return Task.CompletedTask;
                        },
                        OnAuthenticationFailed = ctx =>
                        {
                            Console.WriteLine("[JWT] AuthenticationFailed: " +
                                ctx.Exception.GetType().Name + " - " + ctx.Exception.Message);
                            return Task.CompletedTask;
                        },
                        OnChallenge = ctx =>
                        {
                            Console.WriteLine("[JWT] Challenge: " + ctx.Error + " - " + ctx.ErrorDescription);
                            return Task.CompletedTask;
                        }
                    };

                    o.IncludeErrorDetails = true;
                });

            services.AddAuthorization();

            // --- Repositories ---
            services.AddScoped<ITodoRepository, TodoRepository>();

            // --- Swagger ---
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            return services;
        }
    }
}
