using Betty.Domain.Interfaces.ModelsAbstraction;

namespace Betty.Domain;

public class Wallet : IWallet
{
    public decimal Balance { get; private set; }

    public Wallet(decimal startingBalance = 0)
    {
        if (startingBalance < 0) throw new ArgumentException("Starting balance cannot be negative.");
        Balance = startingBalance;
    }

    public void Add(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive.");
        Balance += amount;
    }

    public void Subtract(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive.");
        Balance -= amount;
    }
}