using Example;
using Example.Components;
using Microsoft.Azure.SignalR;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
var signalR = builder.Configuration["Azure:SignalR:ConnectionString"]
    ?? throw new InvalidOperationException("Configure Azure__SignalR__ConnectionString for your real Azure SignalR Service.");
builder.Services.AddSignalR().AddAzureSignalR(options =>
{
    options.ConnectionString = signalR;
    options.ServerStickyMode = ServerStickyMode.Required;
});
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 256 }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
public partial class Program
{
}
