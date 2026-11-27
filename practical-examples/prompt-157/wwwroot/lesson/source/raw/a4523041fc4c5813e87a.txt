using Microsoft.EntityFrameworkCore;

namespace Example;
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Version { get; set; }
    public bool IsDeleted { get; set; }
}

public class CatalogDb(DbContextOptions<CatalogDb> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Product>().Property(x => x.Version).IsConcurrencyToken();
        b.Entity<Product>().HasQueryFilter(x => !x.IsDeleted);
    }
}

public class CatalogService(IDbContextFactory<CatalogDb> factory)
{
    public async Task<int> Count()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Products.CountAsync();
    }

    public async Task<Product[]> All(string query = "", int page = 0)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Products.AsNoTracking().Where(x => x.Name.Contains(query)).OrderBy(x => x.Name).Skip(page * 5).Take(5).ToArrayAsync();
    }

    public async Task Add(string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name) || price < 0)
            throw new ArgumentException("Name and nonnegative price required");
        await using var db = await factory.CreateDbContextAsync();
        db.Products.Add(new() { Name = name, Price = price, Version = 1 });
        await db.SaveChangesAsync();
    }

    public async Task<bool> Update(Product row)
    {
        await using var db = await factory.CreateDbContextAsync();
        var original = row.Version;
        row.Version++;
        db.Attach(row);
        db.Entry(row).State = EntityState.Modified;
        db.Entry(row).Property(x => x.Version).OriginalValue = original;
        try
        {
            await db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            row.Version = original;
            return false;
        }
    }

    public async Task Delete(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        var row = await db.Products.FindAsync(id);
        if (row is not null)
        {
            row.IsDeleted = true;
            row.Version++;
            await db.SaveChangesAsync();
        }
    }

    public async Task Transfer(bool failAfterFirst = false)
    {
        await using var db = await factory.CreateDbContextAsync();
        await using var tx = await db.Database.BeginTransactionAsync();
        db.Products.Add(new() { Name = "Workshop pack", Price = 49, Version = 1 });
        await db.SaveChangesAsync();
        if (failAfterFirst)
            throw new InvalidOperationException("Failure after first insert; transaction rolled back.");
        db.Products.Add(new() { Name = "Pack delivery", Price = 0, Version = 1 });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }
}
