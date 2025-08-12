namespace Betty.Domain.Interfaces;

public interface IRandomNumberGenerator
{
    int Next(int minValue, int maxValue);
    double NextDouble();
}