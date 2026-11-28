using Example;
using Example.Components;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;
using OpenTelemetry.Logs;
using Microsoft.OpenTelemetry;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
var configured = !string.IsNullOrWhiteSpace(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]);
if (configured)
{
    builder.UseMicrosoftOpenTelemetry(options => options.Exporters = ExportTarget.AzureMonitor);
    builder.Services.ConfigureOpenTelemetryTracerProvider((services, traces) => traces.AddSource(CourseTelemetry.SourceName));
    builder.Services.ConfigureOpenTelemetryMeterProvider((services, metrics) => metrics.AddMeter(CourseTelemetry.MeterName));
}
builder.Services.AddSingleton<CourseTelemetry>();
builder.Services.AddHttpClient();
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", prompt = 259 }));
app.MapGet("/telemetry/observe", (CourseTelemetry telemetry) => configured
    ? Results.Ok(telemetry.Observe())
    : Results.Problem("Configure APPLICATIONINSIGHTS_CONNECTION_STRING for a real Application Insights resource.", statusCode: 503));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
public partial class Program
{
}
