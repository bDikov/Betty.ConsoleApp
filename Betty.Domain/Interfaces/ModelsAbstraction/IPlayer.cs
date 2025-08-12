namespace Betty.Domain.Interfaces.ModelsAbstraction;

public interface IPlayer
{
    string Name { get; }
    void Deposit(decimal amount);
    void Withdraw(decimal amount);
    string PlaceBet(decimal betAmount);
    string GetCurrentBalance();
}