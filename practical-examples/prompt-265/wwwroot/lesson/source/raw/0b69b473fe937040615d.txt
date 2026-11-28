using Example;
using Example.Components;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using AGUI.Server;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddScoped<Microsoft.Extensions.AI.IChatClient>(sp => Foundry.Create(sp.GetRequiredService<IConfiguration>()));
builder.Services.AddAGUIServer();
// Local single-user lesson: retain the pending tool request across its approval response.
#pragma warning disable MAAI001 // Pinned Agent Framework session-store API is experimental.
builder.Services.AddKeyedSingleton<AgentSessionStore, InMemoryAgentSessionStore>("ApprovedBooking");
#pragma warning restore MAAI001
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
var tool = new ApprovalRequiredAIFunction(AIFunctionFactory.Create(BookingTool.Save, name: "book_workshop", description: "Request a workshop booking using its title. The application obtains human approval before this tool executes."));
var agent = chat.AsAIAgent(new ChatClientAgentOptions { Name = "ApprovedBooking", ChatOptions = new ChatOptions { Instructions = "For a booking request, call book_workshop with the requested title. Do not ask for confirmation in chat: the application collects explicit approval through the tool boundary. Stop after rejection.", Tools = [tool] } });
app.MapAGUIServer("/assistant", agent);
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 265 }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
public partial class Program
{
}
