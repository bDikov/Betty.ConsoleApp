namespace Betty.Application.Interfaces;

public interface IExecutor
{
    string Execute(ICommand command, GameSession session);
}