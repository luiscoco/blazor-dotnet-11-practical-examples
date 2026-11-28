using System.Diagnostics;
using System.Diagnostics.Metrics;
namespace Example;
public sealed class CourseTelemetry(ILogger<CourseTelemetry> logger)
{
    public const string SourceName = "Blazor.Course.Observations";
    public const string MeterName = "Blazor.Course.Metrics";
    private static readonly ActivitySource Source = new(SourceName);
    private static readonly Meter Meter = new(MeterName);
    private static readonly Counter<long> Observations = Meter.CreateCounter<long>("workshop.observations", "observations");
    private static readonly Histogram<double> Duration = Meter.CreateHistogram<double>("workshop.observation.duration", "ms");
    public object Observe()
    {
        var timer = Stopwatch.StartNew();
        var runId = Guid.NewGuid().ToString("N");
        using var activity = Source.StartActivity("workshop.observe");
        activity?.SetTag("course.run_id", runId);
        activity?.SetTag("course.prompt", 259);
        Observations.Add(1, new KeyValuePair<string, object?>("course.prompt", 259));
        logger.LogInformation("Workshop observation {RunId} emitted", runId);
        Duration.Record(timer.Elapsed.TotalMilliseconds);
        return new { runId, traceId = Activity.Current?.TraceId.ToHexString(), counter = "workshop.observations", histogram = "workshop.observation.duration", message = "Observation emitted; verify ingestion in Application Insights." };
    }
}
