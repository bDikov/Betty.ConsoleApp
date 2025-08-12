namespace Betty.Application.Interfaces;

public interface IRequestParser
{
    ICommand Parse(string commandLine);
}