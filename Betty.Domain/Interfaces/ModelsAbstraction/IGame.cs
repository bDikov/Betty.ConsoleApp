namespace Betty.Domain.Interfaces.ModelsAbstraction;

public interface IGame
{
    string Play(decimal betAmount, out decimal winAmount);
}