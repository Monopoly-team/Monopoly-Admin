using System.ComponentModel.DataAnnotations;

namespace Monopoly.AdminJournal.Web;

public sealed class AdminAction
{
    public Guid Id { get; set; }
    public Guid MatchId { get; set; }
    public Match Match { get; set; } = null!;
    public DateTimeOffset ExecutedAt { get; set; }
    public int PlayerId { get; set; }
    [MaxLength(100)] public string PlayerName { get; set; } = "";
    [MaxLength(20)] public string Action { get; set; } = "";
    public int? Amount { get; set; }
    [MaxLength(1000)] public string? Reason { get; set; }
    public bool Applied { get; set; }

    public string DisplayAction => Action switch
    {
        "fine" => "Штраф",
        "bonus" => "Бонус",
        "set_balance" => "Изменение баланса",
        "kick" => "Исключение игрока",
        _ => Action
    };
}
