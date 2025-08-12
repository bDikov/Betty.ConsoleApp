using Betty.Domain;
using Betty.Domain.Interfaces;

namespace Betty.Infrastructure;

public class WinCalculator : IWinCalculator
{
    public decimal CalculateWinAmount(GameOutcome outcome, decimal betAmount, IRandomNumberGenerator rng)
    {
        decimal multiplier = outcome.MinMultiplier;
        if (outcome.MinMultiplier != outcome.MaxMultiplier)
        {
            var luck = (decimal)rng.NextDouble();
            multiplier = outcome.MinMultiplier + luck * (outcome.MaxMultiplier - outcome.MinMultiplier);
        }
        return Math.Round(betAmount * multiplier, 2);
    }
}