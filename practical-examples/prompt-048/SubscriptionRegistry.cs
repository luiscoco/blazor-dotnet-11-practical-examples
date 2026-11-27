namespace Example;
public sealed class SubscriptionRegistry
{
    public int Active { get; private set; }

    public event Action? Changed;
    public void Added()
    {
        Active++;
        Changed?.Invoke();
    }

    public void Removed()
    {
        Active--;
        Changed?.Invoke();
    }
}
