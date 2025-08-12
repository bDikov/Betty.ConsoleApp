using Betty.Application.Interfaces;

namespace Betty.Application.Commands
{
    public class SwitchPlayerCommand : ICommand
    {
        private readonly string _playerName;
        public bool ShouldDisplayBalance => false;

        public SwitchPlayerCommand(string playerName)
        {
            if (string.IsNullOrWhiteSpace(playerName))
                throw new ArgumentException("Please provide the name of the player to switch to.");
            _playerName = playerName;
        }

        public string Execute(GameSession session)
        {
            session.SwitchPlayer(_playerName);
            return $"Switched to player '{session.CurrentPlayer.Name}'.";
        }
    }
}