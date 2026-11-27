using Example;
using Example.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 274 }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode().WithBrowserOptions(o => o.LogLevel = LogLevel.Warning);
app.Run();
public partial class Program
{
}
