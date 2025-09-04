using Day2_afternoon;

var builder = WebApplication.CreateBuilder(args);

// service registrations
builder.Services.AddAppServices(builder.Configuration);

var app = builder.Build();

app.UseAppMiddleware();

app.MapAuthEndpoints();
app.MapTodoEndpoints();
RouteHandlerBuilder routeHandlerBuilder = app.MapGet("/health", () => Results.Ok("ok"));

app.Run();
public partial class Program { }
