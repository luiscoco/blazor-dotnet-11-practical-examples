using Example;
using Example.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseSession();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapGet("/cart/new", (HttpContext context) =>
{
    context.Session.SetString("cart", Guid.NewGuid().ToString());
    return Results.Redirect("/");
});
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 128 }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
public partial class Program
{
}
