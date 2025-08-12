using Betty.Application.Interfaces;

namespace Betty.Application.Commands;

public class WithdrawCommand : ICommand
{
    private readonly decimal _amount;
    public bool ShouldDisplayBalance => true;

    public WithdrawCommand(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Withdrawal amount must be positive.");
        _amount = amount;
    }

    public string Execute(GameSession session)
    {
        if (session.CurrentPlayer == null)
            throw new InvalidOperationException("No active player to withdraw from.");
        session.CurrentPlayer.Withdraw(_amount);
        return $"Your withdrawal of ${_amount:F2} was successful.";
    }
}