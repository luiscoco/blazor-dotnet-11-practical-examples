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
var agent = chat.AsAIAgent(new ChatClientAgentOptions { Name = "WorkshopPlanner", ChatOptions = new ChatOptions { Instructions = "Plan the workshop. Report each step with record_step and give a final concise result.", Tools = [AIFunctionFactory.Create((string title, string status) => new StepResult(title, status, DateTimeOffset.UtcNow), name: "record_step")] } });
app.MapAGUIServer("/assistant", agent);
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 270 }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
public partial class Program
{
}
