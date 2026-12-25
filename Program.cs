using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<UserStore>();

var app = builder.Build();

// The outer logging middleware observes the final response status.
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapControllers();

app.MapGet("/", () => Results.Ok(new
{
    name = "User Management API",
    routes = new[] { "GET /api/users", "GET /api/users/{id}",
        "POST /api/users", "PUT /api/users/{id}", "DELETE /api/users/{id}" }
}));

app.Run();
