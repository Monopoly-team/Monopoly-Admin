using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Monopoly.AdminJournal.Web.Pages;

public class MatchDetailsModel(JournalDbContext db) : PageModel
{
    public Match Game { get; private set; } = null!;
    public IReadOnlyList<AdminAction> Actions { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancellationToken)
    {
        var match = await db.Matches.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (match is null)
        {
            return NotFound();
        }

        Game = match;
        Actions = await db.AdminActions.AsNoTracking().Where(action => action.MatchId == id)
            .OrderBy(action => action.ExecutedAt).ThenBy(action => action.Id).ToListAsync(cancellationToken);
        return Page();
    }
}
