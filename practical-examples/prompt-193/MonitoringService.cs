using Microsoft.AspNetCore.SignalR;

namespace Example;
public sealed class MonitoringService(IHubContext<WorkshopHub> hub) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
        while (await timer.WaitForNextTickAsync(stop))
            await hub.Clients.All.SendAsync("metric", new { time = DateTimeOffset.UtcNow, managedBytes = GC.GetTotalMemory(false), workingSet = Environment.WorkingSet }, stop);
    }
}
