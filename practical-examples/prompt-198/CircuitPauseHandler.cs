using Microsoft.AspNetCore.Components.Server.Circuits;

namespace Example;
public sealed class CircuitPauseHandler : CircuitHandler
{
    private Circuit? circuit;
    public override Task OnConnectionUpAsync(Circuit value, CancellationToken ct)
    {
        circuit = value;
        return Task.CompletedTask;
    }

    public override Task OnCircuitClosedAsync(Circuit value, CancellationToken ct)
    {
        circuit = null;
        return Task.CompletedTask;
    }

    public Task<bool> Pause(CancellationToken ct = default) => circuit?.RequestCircuitPauseAsync(ct) ?? Task.FromResult(false);
}
