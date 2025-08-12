using Betty.Application.Interfaces;

namespace Betty.Application;

public class Executor : IExecutor
{
    public string Execute(ICommand command, GameSession session)
    {
        return command.Execute(session);
    }
}