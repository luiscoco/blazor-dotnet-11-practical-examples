using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;

namespace Example;
public class ProjectItem
{
    public int Id { get; set; }
    public string Owner { get; set; } = "";
    public string Title { get; set; } = "";
    public int Version { get; set; }
}

public class ProjectsDb(DbContextOptions<ProjectsDb> o) : DbContext(o)
{
    public DbSet<ProjectItem> Projects => Set<ProjectItem>();

    protected override void OnModelCreating(ModelBuilder b) => b.Entity<ProjectItem>().Property(x => x.Version).IsConcurrencyToken();
}

public sealed class WorkspaceHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var owner = Context.UserIdentifier;
        if (owner is not null)
            await Groups.AddToGroupAsync(Context.ConnectionId, owner);
        await base.OnConnectedAsync();
    }
}

public class ProjectService(IDbContextFactory<ProjectsDb> factory, IHubContext<WorkspaceHub> hub)
{
    private static string Owner(ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException();
    public async Task<ProjectItem[]> List(ClaimsPrincipal user)
    {
        var owner = Owner(user);
        await using var db = await factory.CreateDbContextAsync();
        return await db.Projects.AsNoTracking().Where(p => p.Owner == owner).OrderBy(p => p.Id).ToArrayAsync();
    }

    public async Task Add(ClaimsPrincipal user, string title)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Length > 120)
            throw new ArgumentException("Title is required and must be at most 120 characters");
        var owner = Owner(user);
        await using var db = await factory.CreateDbContextAsync();
        db.Projects.Add(new() { Owner = owner, Title = title, Version = 1 });
        await db.SaveChangesAsync();
        await hub.Clients.Group(owner).SendAsync("changed");
    }

    public async Task<bool> Update(ClaimsPrincipal user, int id, int version, string title)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Length > 120)
            throw new ArgumentException("Invalid title");
        var owner = Owner(user);
        await using var db = await factory.CreateDbContextAsync();
        var count = await db.Projects.Where(x => x.Id == id && x.Owner == owner && x.Version == version).ExecuteUpdateAsync(s => s.SetProperty(x => x.Title, title).SetProperty(x => x.Version, x => x.Version + 1));
        if (count > 0)
            await hub.Clients.Group(owner).SendAsync("changed");
        return count > 0;
    }

    public async Task<bool> Delete(ClaimsPrincipal user, int id, int version)
    {
        var owner = Owner(user);
        await using var db = await factory.CreateDbContextAsync();
        var rows = await db.Projects.Where(p => p.Id == id && p.Owner == owner && p.Version == version).ExecuteDeleteAsync();
        if (rows > 0)
            await hub.Clients.Group(owner).SendAsync("changed");
        return rows > 0;
    }
}
