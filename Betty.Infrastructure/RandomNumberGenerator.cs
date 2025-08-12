using Betty.Domain.Interfaces;

namespace Betty.Infrastructure;

public class RandomNumberGenerator : IRandomNumberGenerator
{
    private readonly Random _random = new Random();
    public int Next(int minValue, int maxValue) => _random.Next(minValue, maxValue);
    public double NextDouble() => _random.NextDouble();
}