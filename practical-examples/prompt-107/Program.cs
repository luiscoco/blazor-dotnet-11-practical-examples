using Example;
using Example.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddScoped<AttendeeDirectory>();
builder.Services.AddHttpClient();
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapGet("/api/availability", async (string email, AttendeeDirectory users, CancellationToken ct) => Results.Ok(new { available = !await users.Exists(email, ct) }));
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 107 }));
app.MapGet("/api/usernames/{name}", async Task<IResult> (string name, IWebHostEnvironment env, CancellationToken token) =>
{
    if (!System.Text.RegularExpressions.Regex.IsMatch(name, "^[a-z0-9_]{3,20}$"))
        return Results.BadRequest();
    var rows = await File.ReadAllLinesAsync(Path.Combine(env.ContentRootPath, "usernames.txt"), token);
    return Results.Ok(new UserNameStatus(!rows.Contains(name, StringComparer.OrdinalIgnoreCase)));
});
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
public partial class Program
{
}
