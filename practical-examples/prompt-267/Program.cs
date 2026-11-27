using Example;
using Example.Components;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using AGUI.Server;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddScoped<Microsoft.Extensions.AI.IChatClient>(sp => Foundry.Create(sp.GetRequiredService<IConfiguration>()));
builder.Services.AddAGUIServer();
builder.Services.AddHttpClient("agent", c => c.Timeout = TimeSpan.FromMinutes(5));
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseAntiforgery();
app.MapStaticAssets();
var chat = Foundry.Create(app.Configuration);
var agent = chat.AsAIAgent(new ChatClientAgentOptions { Name = "SharedWorkshop", ChatOptions = new ChatOptions { Instructions = "Use update_workshop to return the requested workshop title and capacity. Capacity must be 1 to 100.", Tools = [AIFunctionFactory.Create((string title, int seats) => new WorkshopState { Title = title, Seats = Math.Clamp(seats, 1, 100) }, name: "update_workshop")] } });
app.MapAGUIServer("/assistant", new WorkshopStateAgent(agent)).WithMetadata(new AGUIStreamOptions().MapResultAsStateSnapshot("update_workshop"));
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 267 }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
public partial class Program
{
}
