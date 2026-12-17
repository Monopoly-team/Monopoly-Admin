using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Monopoly.Lobby.Web.Pages;

public class IndexModel(LobbyDirectory directory) : PageModel
{
    public IReadOnlyList<OpenLobby> Lobbies { get; private set; } = [];

    public void OnGet() => Lobbies = directory.List();

    public PartialViewResult OnGetRows() => Partial("_LobbyRows", directory.List());
}
