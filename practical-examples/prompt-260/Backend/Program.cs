var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/health", () => Results.Ok());
app.MapGet("/bookings", () => new { confirmed = 24, revenue = 936 });
app.Run();
