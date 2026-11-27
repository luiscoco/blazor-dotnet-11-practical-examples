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
var tool = new ApprovalRequiredAIFunction(AIFunctionFactory.Create(BookingTool.Save, name: "book_workshop"));
var agent = chat.AsAIAgent(new ChatClientAgentOptions { Name = "ApprovedBooking", ChatOptions = new ChatOptions { Instructions = "Call book_workshop when asked to book. The application collects approval. Stop after rejection.", Tools = [tool] } });
app.MapAGUIServer("/assistant", agent);
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 265 }));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
public partial class Program
{
}
