namespace Betty.Domain.Interfaces.ModelsAbstraction;

public interface IWallet
{
    decimal Balance { get; }
    void Add(decimal amount);
    void Subtract(decimal amount);
}