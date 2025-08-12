using Betty.Domain.Interfaces.ModelsAbstraction;

namespace Betty.Domain;

public class Player : IPlayer
{
    public string Name { get; }
    private readonly IWallet _wallet;
    private readonly IGame _game;

    public Player(string name, IWallet wallet, IGame game)
    {
        Name = name;
        _wallet = wallet;
        _game = game;
    }

    public void Deposit(decimal amount) => _wallet.Add(amount);

    public void Withdraw(decimal amount)
    {
        if (_wallet.Balance < amount)
        {
            throw new InvalidOperationException("Insufficient funds.");
        }
        _wallet.Subtract(amount);
    }

    public string GetCurrentBalance() => $"{Name} your current balance is: ${_wallet.Balance:F2}";

    public string PlaceBet(decimal betAmount)
    {
        if (_wallet.Balance < betAmount)
        {
            throw new InvalidOperationException("Insufficient funds to place this bet.");
        }

        string resultMessage = _game.Play(betAmount, out decimal winAmount);

        _wallet.Subtract(betAmount);
        if (winAmount > 0)
        {
            _wallet.Add(winAmount);
        }

        return resultMessage;
    }
}