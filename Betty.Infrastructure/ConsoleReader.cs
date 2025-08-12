using Betty.Application.Interfaces;

namespace Betty.Infrastructure;

public class ConsoleReader : IReader
{
    public string ReadLine() => Console.ReadLine();
}