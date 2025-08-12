using Betty.Application.Interfaces;
using Betty.Domain.Interfaces.ModelsAbstraction;

namespace Betty.Application.Commands;

public class AddPlayerCommand : ICommand
{
    private readonly string _playerName;
    private readonly IPlayerFactory _playerFactory;
    public bool ShouldDisplayBalance => false;

    public AddPlayerCommand(string playerName, IPlayerFactory playerFactory)
    {
        if (string.IsNullOrWhiteSpace(playerName))
            throw new ArgumentException("Player name cannot be empty.");
        _playerName = playerName;
        _playerFactory = playerFactory;
    }

    public string Execute(GameSession session)
    {
        IPlayer newPlayer = _playerFactory.CreatePlayer(_playerName);
        session.AddPlayer(newPlayer);
        return $"Player '{newPlayer.Name}' added. Switched to '{newPlayer.Name}'.";
    }
}