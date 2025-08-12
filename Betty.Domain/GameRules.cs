namespace Betty.Domain;

public class GameRules
{
    public decimal MinimumBet { get; }
    public decimal MaximumBet { get; }
    public IReadOnlyList<GameOutcome> Outcomes { get; }

    public GameRules(decimal minimumBet, decimal maximumBet, List<GameOutcome> outcomes)
    {
        if (outcomes.Sum(o => o.Probability) != 100)
        {
            throw new ArgumentException("Sum of outcome probabilities must equal 100.");
        }
        MinimumBet = minimumBet;
        MaximumBet = maximumBet;
        Outcomes = outcomes;
    }
}