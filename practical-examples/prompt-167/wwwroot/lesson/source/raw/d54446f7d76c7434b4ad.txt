using Microsoft.EntityFrameworkCore;

namespace Example;
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
}

public class CatalogDb(DbContextOptions<CatalogDb> o) : DbContext(o)
{
    public DbSet<Product> Products => Set<Product>();
}
