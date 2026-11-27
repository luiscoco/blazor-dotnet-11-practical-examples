using Example;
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
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 197 }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode(o => o.ConfigureConnection = c => c.CloseOnAuthenticationExpiration = true);
app.Run();
public partial class Program
{
}
