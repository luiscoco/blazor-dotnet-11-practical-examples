using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Browser;

var b = WebAssemblyHostBuilder.CreateDefault(args);
b.Services.AddSingleton<SingletonStamp>();
b.Services.AddScoped<ScopedStamp>();
b.Services.AddTransient<TransientStamp>();
await b.Build().RunAsync();
