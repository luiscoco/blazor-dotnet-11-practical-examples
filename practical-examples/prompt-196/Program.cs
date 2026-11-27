using Example;
using Example.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddSignalR();
builder.Services.AddAuthentication("Bearer").AddJwtBearer(o =>
{
    o.Authority = builder.Configuration["Identity:Authority"];
    o.Audience = builder.Configuration["Identity:Audience"];
});
builder.Services.AddAuthorization();
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapHub<WorkshopHub>("/workshop", o =>
{
    o.EnableAuthenticationRefresh = true;
    o.CloseOnAuthenticationExpiration = true;
}).RequireAuthorization();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 196 }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
public partial class Program
{
}
