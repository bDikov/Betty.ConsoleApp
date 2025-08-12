using Betty.Domain.Interfaces;
using Betty.Domain.Interfaces.ModelsAbstraction;

namespace Betty.Domain;

public class Game : IGame
{
    private readonly GameRules _rules;
    private readonly IRandomNumberGenerator _rng;
    private readonly IWinCalculator _winCalculator;

    public Game(GameRules rules, IRandomNumberGenerator rng, IWinCalculator winCalculator)
    {
        _rules = rules;
        _rng = rng;
        _winCalculator = winCalculator;
    }

    public string Play(decimal betAmount, out decimal winAmount)
    {
        if (betAmount < _rules.MinimumBet || betAmount > _rules.MaximumBet)
            throw new ArgumentException($"Bet must be between ${_rules.MinimumBet} and ${_rules.MaximumBet}.");

        int roll = _rng.Next(1, 101);
        int cumulativeProbability = 0;

        foreach (var outcome in _rules.Outcomes)
        {
            cumulativeProbability += outcome.Probability;
            if (roll <= cumulativeProbability)
            {
                if (outcome.MaxMultiplier > 0)
                {
                    winAmount = _winCalculator.CalculateWinAmount(outcome, betAmount, _rng);
                }
                else
                {
                    winAmount = 0;
                }

                return string.Format(outcome.MessageFormat, winAmount.ToString("F2"));
            }
        }
        throw new InvalidOperationException("Game outcome could not be determined.");
    }
}