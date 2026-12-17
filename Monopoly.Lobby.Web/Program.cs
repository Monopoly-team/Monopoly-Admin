using System.Net;
using Monopoly.Lobby.Web;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddSingleton<LobbyDirectory>();

var app = builder.Build();
app.UseStaticFiles();
app.MapRazorPages();
app.MapGet("/health", () => Results.NoContent());

app.MapPut("/api/lobbies/{id:guid}", (Guid id, LobbyUpdate update, LobbyDirectory directory) =>
{
    if (!IPAddress.TryParse(update.Host, out var address) ||
        address.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork ||
        update.Port is < 1 or > 65535 ||
        update.Players is not { Length: >= 1 and <= 6 } ||
        update.Players.Any(name => string.IsNullOrWhiteSpace(name) || name.Length > 100))
    {
        return Results.BadRequest();
    }

    directory.Publish(id, address.ToString(), update.Port, update.Players);
    return Results.NoContent();
});

app.MapDelete("/api/lobbies/{id:guid}", (Guid id, LobbyDirectory directory) =>
{
    directory.Remove(id);
    return Results.NoContent();
});

app.Run();
