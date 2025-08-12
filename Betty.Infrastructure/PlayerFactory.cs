using Betty.Application.Interfaces;
using Betty.Domain;
using Betty.Domain.Interfaces.ModelsAbstraction;

namespace Betty.Infrastructure;

public class PlayerFactory : IPlayerFactory
{
    private readonly Func<IWallet> _walletFactory;
    private readonly Func<IGame> _gameFactory;

    public PlayerFactory(
        Func<IWallet> walletFactory,
        Func<IGame> gameFactory)
    {
        _walletFactory = walletFactory;
        _gameFactory = gameFactory;
    }

    public IPlayer CreatePlayer(string name)
    {
        return new Player(name, _walletFactory(), _gameFactory());
    }
}