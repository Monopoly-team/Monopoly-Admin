using Microsoft.EntityFrameworkCore;

namespace Monopoly.AdminJournal.Web;

public sealed record MatchStart(DateTimeOffset StartedAt, string[] Players);

public sealed record AdminActionInput(
    DateTimeOffset ExecutedAt, int PlayerId, string PlayerName, string Action,
    int? Amount, string? Reason, bool Applied);

public class JournalDbContext(DbContextOptions<JournalDbContext> options) : DbContext(options)
{
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<AdminAction> AdminActions => Set<AdminAction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdminAction>().HasIndex(action => new { action.MatchId, action.ExecutedAt });
    }
}
