using Betty.Application.Common;
using Betty.Domain.Interfaces.ModelsAbstraction;

namespace Betty.Application;

public class GameSession
{
    private readonly List<IPlayer> _players = [];
    public IPlayer? CurrentPlayer { get; private set; }

    public void AddPlayer(IPlayer player)
    {
        if (_players.Any(p => p.Name.Equals(player.Name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException(string.Format(ErrorMessages.PlayerExists, player.Name));

        _players.Add(player);
        CurrentPlayer = player;
    }

    public void SwitchPlayer(string name)
    {
        var player = _players.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                ?? throw new KeyNotFoundException(string.Format(ErrorMessages.PlayerNotFound, name));

        CurrentPlayer = player;
    }

    public string ListPlayers()
    {
        if (!_players.Any()) return "No players in the session.";
        return "Players: " + string.Join(", ", _players.Select(p => p.Name));
    }
}