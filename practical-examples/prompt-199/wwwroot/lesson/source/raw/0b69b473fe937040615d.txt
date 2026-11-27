using Example;
using Microsoft.AspNetCore.Components;
using Example.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddSignalR();
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapHub<WorkshopHub>("/workshop");
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 199 }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode().WithBrowserOptions(o => o.AddAutoPause(p => p.HiddenDelay = TimeSpan.FromSeconds(30)));
app.Run();
public partial class Program
{
}
