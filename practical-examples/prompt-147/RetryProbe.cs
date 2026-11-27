namespace Example;
public sealed class RetryProbe
{
    private readonly System.Collections.Concurrent.ConcurrentDictionary<Guid, int> attempts = new();
    public int Next(Guid id)
    {
        if (attempts.Count > 1000)
            attempts.Clear();
        return attempts.AddOrUpdate(id, 1, (_, n) => n + 1);
    }
}
