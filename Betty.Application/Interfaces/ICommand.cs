namespace Betty.Application.Interfaces;

public interface ICommand
{
    string Execute(GameSession session);
    bool ShouldDisplayBalance { get; }
}