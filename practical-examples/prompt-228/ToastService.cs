namespace Example;
public sealed class ToastService
{
    public event Action? Changed;
    public List<(Guid Id, string Text)> Messages { get; } = [];

    public void Add(string text)
    {
        Messages.Add((Guid.NewGuid(), text));
        Changed?.Invoke();
    }

    public void Remove(Guid id)
    {
        Messages.RemoveAll(x => x.Id == id);
        Changed?.Invoke();
    }
}
