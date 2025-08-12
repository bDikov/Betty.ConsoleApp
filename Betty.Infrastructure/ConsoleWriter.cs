using Betty.Application.Interfaces;

namespace Betty.Infrastructure;

public class ConsoleWriter : IWriter
{
    public void WriteLine(string message)
    {
        if (!string.IsNullOrEmpty(message)) Console.WriteLine(message);
    }
    public void Write(string message)
    {
        if (!string.IsNullOrEmpty(message)) Console.Write(message);
    }
}