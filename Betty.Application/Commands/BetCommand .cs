using Betty.Application.Interfaces;

namespace Betty.Application.Commands;

public class BetCommand : ICommand
{
    private readonly decimal _amount;
    public bool ShouldDisplayBalance => true;

    public BetCommand(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Bet amount must be positive.");
        _amount = amount;
    }

    public string Execute(GameSession session)
    {
        if (session.CurrentPlayer == null)
            throw new InvalidOperationException("No active player to place a bet.");
        return session.CurrentPlayer.PlaceBet(_amount);
    }
}