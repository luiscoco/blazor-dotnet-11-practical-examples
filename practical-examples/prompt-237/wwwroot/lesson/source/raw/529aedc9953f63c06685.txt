using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<SyncDb>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Sync") ?? "Data Source=sync.db"));
var allowedOrigin = builder.Configuration["AllowedOrigin"] ?? "http://localhost:5337";
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(allowedOrigin).AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
app.UseCors();
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<SyncDb>().Database.EnsureCreated();
}

app.MapGet("/products", async (SyncDb db) => await db.Products.AsNoTracking().ToArrayAsync());
app.MapPost("/sync", async (Change change, SyncDb db) =>
{
    if (change.OperationId == Guid.Empty || string.IsNullOrWhiteSpace(change.Name) || change.Name.Length > 120)
        return Results.BadRequest();
    await using var tx = await db.Database.BeginTransactionAsync();
    if (await db.Operations.AnyAsync(x => x.Id == change.OperationId))
        return Results.Ok(new { duplicate = true });
    var row = await db.Products.FindAsync(1);
    if ((row?.Version ?? 0) != change.Version)
        return Results.Conflict(new { current = row });
    if (row is null)
    {
        row = new()
        {
            Id = 1
        };
        db.Products.Add(row);
    }

    row.Name = change.Name;
    row.Version++;
    db.Operations.Add(new() { Id = change.OperationId });
    await db.SaveChangesAsync();
    await tx.CommitAsync();
    return Results.Ok(row);
});
app.Run();
record Change(Guid OperationId, string Name, int Version);
class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Version { get; set; }
}

class Operation
{
    public Guid Id { get; set; }
}

class SyncDb(DbContextOptions<SyncDb> o) : DbContext(o)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Operation> Operations => Set<Operation>();
}
