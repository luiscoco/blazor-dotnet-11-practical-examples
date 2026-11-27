namespace Example;
public sealed class WorkshopCatalog
{
    public Guid Id { get; } = Guid.NewGuid();

    public string[] All() => ["Blazor basics", "Accessible forms", "Secure APIs"];
}
