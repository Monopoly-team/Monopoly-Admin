namespace Monopoly.AdminJournal.Web;

public sealed class Match
{
    public Guid Id { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public string[] Players { get; set; } = [];
    public ICollection<AdminAction> Actions { get; set; } = new List<AdminAction>();
}
