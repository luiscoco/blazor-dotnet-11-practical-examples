namespace Example;
public sealed class CartState
{
    public event Action? Changed;
    public int Seats { get; private set; }

    public void Add()
    {
        Seats++;
        Changed?.Invoke();
    }

    public void Clear()
    {
        Seats = 0;
        Changed?.Invoke();
    }
}
