using Microsoft.EntityFrameworkCore;

namespace Example;
public class Proposal
{
    public string Owner { get; set; } = "";
    public Guid Id { get; set; }
    public string Text { get; set; } = "";
    public DateTime Expires { get; set; }
    public bool Consumed { get; set; }
    public int ExpectedVersion { get; set; }
}

public class ApprovedNote
{
    public string Owner { get; set; } = "";
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public int Version { get; set; }
}

public class ProposalDb(DbContextOptions<ProposalDb> o) : DbContext(o)
{
    public DbSet<Proposal> Proposals => Set<Proposal>();
    public DbSet<ApprovedNote> Notes => Set<ApprovedNote>();
}

public class ProposalService(IDbContextFactory<ProposalDb> factory)
{
    public async Task<Guid> Propose(string owner, string text)
    {
        if (text.Length > 4000)
            throw new ArgumentException("Proposal too long");
        await using var db = await factory.CreateDbContextAsync();
        var note = await db.Notes.SingleOrDefaultAsync(x => x.Owner == owner);
        var p = new Proposal
        {
            Owner = owner,
            Id = Guid.NewGuid(),
            Text = text,
            Expires = DateTime.UtcNow.AddMinutes(5),
            ExpectedVersion = note?.Version ?? 0
        };
        db.Proposals.Add(p);
        await db.SaveChangesAsync();
        return p.Id;
    }

    public async Task<string> Approve(string owner, Guid id)
    {
        await using var db = await factory.CreateDbContextAsync();
        await using var tx = await db.Database.BeginTransactionAsync();
        var p = await db.Proposals.SingleAsync(x => x.Id == id && x.Owner == owner);
        if (p.Consumed || p.Expires < DateTime.UtcNow)
            return "Proposal used or expired";
        var note = await db.Notes.SingleOrDefaultAsync(x => x.Owner == owner);
        if ((note?.Version ?? 0) != p.ExpectedVersion)
            return "Conflict: generate a fresh proposal";
        if (note is null)
        {
            note = new()
            {
                Owner = owner
            };
            db.Notes.Add(note);
        }

        note.Text = p.Text;
        note.Version++;
        p.Consumed = true;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return "Approved and committed once";
    }
}
