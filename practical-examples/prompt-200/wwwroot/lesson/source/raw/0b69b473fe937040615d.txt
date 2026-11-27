using Example;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Web;
using Example.Components;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Home>("#app");
builder.RootComponents.Add<Course.Learning.LessonGuide>("#lesson-guide");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddSingleton<TickState>();
builder.Services.AddHostedService<Example.TickService>();
await builder.Build().RunAsync();
