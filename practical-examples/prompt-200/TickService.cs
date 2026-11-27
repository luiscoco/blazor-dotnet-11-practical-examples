using Microsoft.Extensions.Hosting;

namespace Example;
public sealed class TickState
{
    public int Count { get; private set; }
    public DateTimeOffset? LastTick { get; private set; }

    public event Action? Changed;
    public void Tick()
    {
        Count++;
        LastTick = DateTimeOffset.UtcNow;
        Changed?.Invoke();
    }
}

public sealed class TickService(TickState state) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(2));
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
                state.Tick();
        }
        catch (OperationCanceledException)
        {
        }
    }
}
