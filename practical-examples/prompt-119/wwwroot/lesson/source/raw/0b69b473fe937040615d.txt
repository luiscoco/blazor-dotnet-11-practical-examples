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
app.MapGet("/api/config", (IConfiguration config) => new { apiBase = config["Public:ApiBase"], supportEmail = config["Public:SupportEmail"] });
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 119 }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
public partial class Program
{
}
