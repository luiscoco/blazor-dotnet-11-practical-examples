using Example;
using Microsoft.Extensions.Http.Resilience;
using Example.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddSingleton<ProductStore>();
builder.Services.AddSingleton<RetryProbe>();
builder.Services.AddHttpClient("products").AddStandardResilienceHandler(o => o.Retry.DisableForUnsafeHttpMethods());
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapGet("/api/products", (ProductStore store) => store.All());
app.MapPost("/api/products", (ProductInput input, ProductStore store) => string.IsNullOrWhiteSpace(input.Name) || input.Price < 0 ? Results.ValidationProblem(new Dictionary<string, string[]> { { "product", ["Name is required and price must be nonnegative."] } }) : Results.Created("/api/products", store.Add(input)));
app.MapPut("/api/products/{id:int}", (int id, ProductInput input, ProductStore store) => input.Price < 0 || string.IsNullOrWhiteSpace(input.Name) ? Results.BadRequest() : store.Update(id, input) ? Results.NoContent() : Results.NotFound());
app.MapPatch("/api/products/{id:int}", (int id, ProductInput input, ProductStore store) => input.Price < 0 || string.IsNullOrWhiteSpace(input.Name) ? Results.BadRequest() : store.Update(id, input) ? Results.NoContent() : Results.NotFound());
app.MapDelete("/api/products/{id:int}", (int id, ProductStore store) => store.Delete(id) ? Results.NoContent() : Results.NotFound());
app.MapGet("/api/retry-probe/{id:guid}", (Guid id, RetryProbe probe) =>
{
    var attempt = probe.Next(id);
    return attempt < 3 ? Results.StatusCode(503) : Results.Ok(new { attempts = attempt, message = "Recovered after two real HTTP 503 responses" });
});
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 147 }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
public partial class Program
{
}
