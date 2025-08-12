using Betty.Application;
using Betty.Application.Interfaces;
using Betty.ConsoleApp.Core;
using Betty.Domain;
using Betty.Domain.Interfaces;
using Betty.Domain.Interfaces.ModelsAbstraction;
using Betty.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Betty.ConsoleApp;

public class Program
{
    public static void Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                services.AddSingleton<IEngine, Engine>();
                services.AddSingleton<IWriter, ConsoleWriter>();
                services.AddSingleton<IReader, ConsoleReader>();
                services.AddSingleton<IRequestParser, RequestParser>();
                services.AddSingleton<IExecutor, Executor>();
                services.AddSingleton<IPlayerFactory, PlayerFactory>();
                services.AddSingleton<IRandomNumberGenerator, RandomNumberGenerator>();
                services.AddSingleton<IWinCalculator, WinCalculator>();
                services.AddSingleton<GameSession>();
                services.AddTransient<IWallet, Wallet>();
                services.AddTransient<IPlayer, Player>();
                services.AddTransient<IGame, Game>();

                services.AddSingleton<Func<IWallet>>(x => () => x.GetRequiredService<IWallet>());
                services.AddSingleton<Func<IGame>>(x => () => x.GetRequiredService<IGame>());

                services.AddSingleton(provider =>
                {
                    var outcomes = new List<GameOutcome>
                    {
                        new GameOutcome("Loss", 50, 0, 0, "No luck this time!"),

                        new GameOutcome("Small Win", 40, 1.0m, 2.0m, "Congrats - you won ${0}!"),

                        new GameOutcome("Jackpot", 10, 2.0m, 10.0m, "JACKPOT! You won ${0}!")
                    };
                    return new GameRules(minimumBet: 1, maximumBet: 10, outcomes);
                });
            })
            .Build();

        var engine = host.Services.GetRequiredService<IEngine>();
        engine.Run();
    }
}