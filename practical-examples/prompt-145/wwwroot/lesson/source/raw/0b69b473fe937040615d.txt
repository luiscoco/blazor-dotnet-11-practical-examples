using Example;
using Example.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddSingleton<ProductStore>();
builder.Services.AddHttpClient("products", c => c.Timeout = TimeSpan.FromSeconds(10));
builder.Services.AddProblemDetails();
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
app.MapGet("/api/failure", () => Results.Problem("The requested product does not exist.", statusCode: 404));
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 145 }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
public partial class Program
{
}
