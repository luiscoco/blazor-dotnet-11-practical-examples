using Example;
using Example.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddSingleton<ProductStore>();
builder.Services.AddHttpClient("products", c => c.Timeout = TimeSpan.FromSeconds(10));
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapGet("/api/stream", async (HttpContext context) =>
{
    context.Response.ContentType = "application/x-ndjson";
    for (int i = 1; i <= 8; i++)
    {
        await context.Response.WriteAsync($"{{\"stock\":{i}}}\n", context.RequestAborted);
        await context.Response.Body.FlushAsync(context.RequestAborted);
        await Task.Delay(400, context.RequestAborted);
    }
});
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 149 }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
public partial class Program
{
}
