namespace Betty.Domain;

public class GameOutcome
{
    public string Name { get; }
    public int Probability { get; }
    public decimal MinMultiplier { get; }
    public decimal MaxMultiplier { get; }
    public string MessageFormat { get; }

    public GameOutcome(string name, int probability, decimal minMultiplier, decimal maxMultiplier, string messageFormat)
    {
        Name = name;
        Probability = probability;
        MinMultiplier = minMultiplier;
        MaxMultiplier = maxMultiplier;
        MessageFormat = messageFormat;
    }
}