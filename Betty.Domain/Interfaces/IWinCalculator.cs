namespace Betty.Domain.Interfaces;

public interface IWinCalculator
{
    decimal CalculateWinAmount(GameOutcome outcome, decimal betAmount, IRandomNumberGenerator rng);
}