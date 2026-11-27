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
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.Transfer(true));
            Assert.Equal(0, await service.Count());
            await service.Transfer();
            Assert.Equal(2, await service.Count());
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
