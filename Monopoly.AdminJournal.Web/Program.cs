using Microsoft.EntityFrameworkCore;
using Monopoly.AdminJournal.Web;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddDbContext<JournalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Journal")));

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
    await db.Database.MigrateAsync();
}

app.UseStaticFiles();
app.MapRazorPages();
app.MapGet("/health", () => Results.NoContent());

app.MapPut("/api/matches/{id:guid}", async (Guid id, MatchStart input, JournalDbContext db, CancellationToken cancellationToken) =>
{
    if (id == Guid.Empty || input.StartedAt == default ||
        input.Players is not { Length: >= 2 and <= 6 } ||
        input.Players.Any(name => string.IsNullOrWhiteSpace(name) || name.Length > 100))
    {
        return Results.BadRequest();
    }

    if (!await db.Matches.AnyAsync(match => match.Id == id, cancellationToken))
    {
        db.Matches.Add(new Match { Id = id, StartedAt = input.StartedAt, Players = input.Players });
        await db.SaveChangesAsync(cancellationToken);
    }

    return Results.NoContent();
});

app.MapPut("/api/matches/{matchId:guid}/actions/{id:guid}", async (
    Guid matchId, Guid id, AdminActionInput input, JournalDbContext db, CancellationToken cancellationToken) =>
{
    if (id == Guid.Empty || input.ExecutedAt == default || input.PlayerId <= 0 ||
        string.IsNullOrWhiteSpace(input.PlayerName) || input.PlayerName.Length > 100 ||
        input.Action is not ("fine" or "bonus" or "set_balance" or "kick") ||
        input.Reason?.Length > 1000)
    {
        return Results.BadRequest();
    }

    if (!await db.Matches.AnyAsync(match => match.Id == matchId, cancellationToken))
    {
        return Results.NotFound();
    }

    if (!await db.AdminActions.AnyAsync(action => action.Id == id, cancellationToken))
    {
        db.AdminActions.Add(new AdminAction
        {
            Id = id, MatchId = matchId, ExecutedAt = input.ExecutedAt,
            PlayerId = input.PlayerId, PlayerName = input.PlayerName, Action = input.Action,
            Amount = input.Amount, Reason = input.Reason, Applied = input.Applied
        });
        await db.SaveChangesAsync(cancellationToken);
    }

    return Results.NoContent();
});

app.Run();
