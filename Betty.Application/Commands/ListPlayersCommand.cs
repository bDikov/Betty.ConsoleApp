using Betty.Application.Interfaces;

namespace Betty.Application.Commands
{
    public class ListPlayersCommand : ICommand
    {
        public bool ShouldDisplayBalance => false;

        public string Execute(GameSession session)
        {
            return session.ListPlayers();
        }
    }
}