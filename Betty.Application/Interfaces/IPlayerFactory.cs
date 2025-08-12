using Betty.Domain.Interfaces.ModelsAbstraction;

namespace Betty.Application.Interfaces;

public interface IPlayerFactory
{
    IPlayer CreatePlayer(string name);
}