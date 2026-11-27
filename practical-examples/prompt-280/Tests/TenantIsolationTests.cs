using Xunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Example;

public class TenantIsolationTests
{
    private static ClaimsPrincipal User(string id) => new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, id)], "test"));
    [Fact]
    public async Task OtherUserCannotReadEditOrDeleteProjects()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ProjectsDb>().UseSqlite(connection).Options;
        await using (var db = new ProjectsDb(options))
            await db.Database.EnsureCreatedAsync();
        var service = new ProjectService(new Factory(options), new Hub());
        await service.Add(User("alice"), "Private workshop");
        var aliceRows = await service.List(User("alice"));
        Assert.Single(aliceRows);
        Assert.Empty(await service.List(User("bob")));
        Assert.False(await service.Update(User("bob"), aliceRows[0].Id, 1, "Stolen"));
        Assert.False(await service.Delete(User("bob"), aliceRows[0].Id, 1));
        Assert.True(await service.Update(User("alice"), aliceRows[0].Id, 1, "Updated"));
        Assert.False(await service.Update(User("alice"), aliceRows[0].Id, 1, "Stale"));
    }

    [Fact]
    public async Task AnonymousCannotQueryProjects()
    {
        var options = new DbContextOptionsBuilder<ProjectsDb>().UseSqlite("Data Source=:memory:").Options;
        var service = new ProjectService(new Factory(options), new Hub());
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.List(new ClaimsPrincipal()));
    }

    private sealed class Factory(DbContextOptions<ProjectsDb> options) : IDbContextFactory<ProjectsDb>
    {
        public ProjectsDb CreateDbContext() => new(options);
    }

    private sealed class Hub : IHubContext<WorkspaceHub>
    {
        public IHubClients Clients { get; } = new TestHubClients();
        public IGroupManager Groups => throw new NotSupportedException();
    }

    private sealed class Proxy : IClientProxy
    {
        public Task SendCoreAsync(string method, object? [] args, CancellationToken ct = default) => Task.CompletedTask;
    }

    private sealed class TestHubClients : IHubClients
    {
        private readonly IClientProxy proxy = new Proxy();
        public IClientProxy All => proxy;

        public IClientProxy AllExcept(IReadOnlyList<string> x) => proxy;
        public IClientProxy Client(string x) => proxy;
        public IClientProxy Clients(IReadOnlyList<string> x) => proxy;
        public IClientProxy Group(string x) => proxy;
        public IClientProxy GroupExcept(string x, IReadOnlyList<string> y) => proxy;
        public IClientProxy Groups(IReadOnlyList<string> x) => proxy;
        public IClientProxy User(string x) => proxy;
        public IClientProxy Users(IReadOnlyList<string> x) => proxy;
    }
}
