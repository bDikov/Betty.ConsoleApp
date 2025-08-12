using Betty.Application.Interfaces;

namespace Betty.Application.Commands;

public class DepositCommand : ICommand
{
    private readonly decimal _amount;
    public bool ShouldDisplayBalance => true;

    public DepositCommand(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit amount must be positive.");
        _amount = amount;
    }

    public string Execute(GameSession session)
    {
        if (session.CurrentPlayer == null)
            throw new InvalidOperationException("No active player to deposit to.");
        session.CurrentPlayer.Deposit(_amount);
        return $"Your deposit of ${_amount:F2} was successful.";
    }
}