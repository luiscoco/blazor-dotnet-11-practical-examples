namespace Example;
public sealed class ProductStore
{
    private readonly object gate = new();
    private readonly Dictionary<int, Product> rows = new()
    {
        [1] = new(1, "Notebook", 9m),
        [2] = new(2, "Workshop ticket", 39m)
    };
    private int next = 3;
    public Product[] All()
    {
        lock (gate)
            return rows.Values.OrderBy(x => x.Id).ToArray();
    }

    public Product Add(ProductInput p)
    {
        lock (gate)
        {
            var row = new Product(next++, p.Name, p.Price);
            rows[row.Id] = row;
            return row;
        }
    }

    public bool Update(int id, ProductInput p)
    {
        lock (gate)
        {
            if (!rows.ContainsKey(id))
                return false;
            rows[id] = new(id, p.Name, p.Price);
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (gate)
            return rows.Remove(id);
    }
}
