namespace Example;
public sealed class CatalogService
{
    private int requests;
    public int RequestCount => requests;

    public async Task<string[]> Load()
    {
        Interlocked.Increment(ref requests);
        await Task.Delay(300);
        return["Razor", "Forms", "APIs"];
    }
}
