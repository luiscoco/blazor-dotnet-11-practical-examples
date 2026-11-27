using Microsoft.EntityFrameworkCore;
using Bunit;
using Xunit;
using Example;
using Example.Components;
using Microsoft.Extensions.DependencyInjection;

public class LessonTests
{
    [Fact]
    public async Task DatabaseBehaviorIsRealAndIsolated()
    {
        var path = Path.Combine(Path.GetTempPath(), "lesson-" + Guid.NewGuid() + ".db");
        try
        {
            var factory = new Factory(path);
            await using (var db = factory.CreateDbContext())
                await db.Database.EnsureCreatedAsync();
            var service = new CatalogService(factory);
            await service.Add("Original", 9);
            var a = (await service.All())[0];
            var b = new Product
            {
                Id = a.Id,
                Name = "Stale",
                Price = 9,
                Version = a.Version
            };
            a.Name = "Updated";
            Assert.True(await service.Update(a));
            Assert.False(await service.Update(b));
            Assert.Equal(1, b.Version);
            Assert.Equal("Updated", (await service.All())[0].Name);
        }
        finally
        {
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    private sealed class Factory(string path) : Microsoft.EntityFrameworkCore.IDbContextFactory<CatalogDb>
    {
        public CatalogDb CreateDbContext() => new(new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<CatalogDb>().UseSqlite("Data Source=" + path).Options);
    }
}
