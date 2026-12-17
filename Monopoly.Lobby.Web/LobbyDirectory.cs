namespace Monopoly.Lobby.Web;

public sealed record LobbyUpdate(string Host, int Port, string[] Players);

public sealed record OpenLobby(Guid Id, string Host, int Port, string[] Players, DateTimeOffset ExpiresAt)
{
    public string JoinLink => $"tcpmonopoly://join?host={Host}&port={Port}";
}

public sealed class LobbyDirectory
{
    private static readonly TimeSpan Lease = TimeSpan.FromSeconds(20);
    private readonly object _gate = new();
    private readonly Dictionary<Guid, OpenLobby> _lobbies = new();

    public void Publish(Guid id, string host, int port, string[] players)
    {
        lock (_gate)
        {
            var now = DateTimeOffset.UtcNow;
            RemoveExpired(now);
            _lobbies[id] = new OpenLobby(id, host, port, players, now + Lease);
        }
    }

    public void Remove(Guid id)
    {
        lock (_gate)
        {
            _lobbies.Remove(id);
        }
    }

    public IReadOnlyList<OpenLobby> List()
    {
        lock (_gate)
        {
            RemoveExpired(DateTimeOffset.UtcNow);
            return _lobbies.Values.OrderBy(lobby => lobby.Host).ThenBy(lobby => lobby.Id).ToArray();
        }
    }

    private void RemoveExpired(DateTimeOffset now)
    {
        foreach (var id in _lobbies.Where(entry => entry.Value.ExpiresAt <= now).Select(entry => entry.Key).ToArray())
        {
            _lobbies.Remove(id);
        }
    }
}
