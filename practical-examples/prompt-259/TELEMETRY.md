# Observe actual traces, logs, and metrics

Configure `APPLICATIONINSIGHTS_CONNECTION_STRING` in the server environment for your own Application Insights resource, then start the app. The connection string is never rendered into the browser.

**Emit real telemetry observation** calls the application's HTTP endpoint. `CourseTelemetry` creates an activity, emits a structured log, increments `workshop.observations`, and records `workshop.observation.duration`. The response contains the actual trace ID and a unique run ID. Open Application Insights and find that trace and its related log; allow the metrics export interval to complete before inspecting custom metrics.

The example uses `Microsoft.OpenTelemetry` and the Azure Monitor exporter. Without a configured provider, the observation endpoint returns HTTP 503. See [Microsoft's current OpenTelemetry setup documentation](https://learn.microsoft.com/en-us/azure/azure-monitor/app/opentelemetry-enable?tabs=aspnetcore).
