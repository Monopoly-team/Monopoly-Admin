using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Monopoly.AdminJournal.Web.Pages;

public class IndexModel(JournalDbContext db) : PageModel
{
    public IReadOnlyList<Match> Matches { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Matches = await db.Matches.AsNoTracking()
            .OrderByDescending(match => match.StartedAt).ThenBy(match => match.Id)
            .ToListAsync(cancellationToken);
    }
}
