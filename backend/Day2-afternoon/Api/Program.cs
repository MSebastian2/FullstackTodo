using Day2Afternoon.Api.Endpoints;      // MapAuthEndpoints, MapTodoEndpoints
using Day2Afternoon.Infrastructure.Config; // AddAppServices (or AddInfrastructure if you renamed it)

var builder = WebApplication.CreateBuilder(args);

// Swagger (you can also keep this inside AddAppServices if you prefer)
builder.Services.AddEndpointsApiExplorer().AddSwaggerGen();

// Infra registrations (DbContext, repos, auth/JWT, CORS, etc.)
builder.Services.AddAppServices(builder.Configuration);
// If you created Application layer DI: builder.Services.AddApplication();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapTodoEndpoints();

app.Run();
