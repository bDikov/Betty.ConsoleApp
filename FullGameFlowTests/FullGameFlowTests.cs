using Betty.Application;
using Betty.Application.Interfaces;
using Betty.ConsoleApp.Core;
using Betty.Domain;
using Betty.Domain.Interfaces;
using Betty.Domain.Interfaces.ModelsAbstraction;
using Betty.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;

namespace FullGameFlowTests
{
    [TestClass]
    public class FullGameFlowTests
    {
        private IHost _host;
        private IRequestParser _parser;
        private IExecutor _executor;
        private GameSession _session;

        [TestInitialize]
        public void TestInitialize()
        {
            // 1. Build the REAL application host, exactly as in Program.cs
            // This wires up all your real classes together.
            _host = Host.CreateDefaultBuilder()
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
                        var outcomes = new List<GameOutcome> { new GameOutcome("Guaranteed Win", 100, 2, 2, "You won!") };
                        return new GameRules(1, 10, outcomes);
                    });
                })
                .Build();

            // 2. Get the required services from the fully built container
            _parser = _host.Services.GetRequiredService<IRequestParser>();
            _executor = _host.Services.GetRequiredService<IExecutor>();
            _session = _host.Services.GetRequiredService<GameSession>();
        }

        [TestMethod]
        public void FullGameFlow_AddDepositAndBet_ShouldResultInCorrectFinalBalance()
        {
            // Arrange: Simulate a sequence of user inputs
            string addPlayerInput = "addplayer Alice";
            string depositInput = "deposit 100";
            string betInput = "bet 10";

            // Act:
            // Step 1: Add a player
            var addPlayerCommand = _parser.Parse(addPlayerInput);
            _executor.Execute(addPlayerCommand, _session);

            // Step 2: Deposit money
            var depositCommand = _parser.Parse(depositInput);
            _executor.Execute(depositCommand, _session);

            // Step 3: Place a bet
            var betCommand = _parser.Parse(betInput);
            _executor.Execute(betCommand, _session);

            // Assert: Check the final state of the application
            Assert.IsNotNull(_session.CurrentPlayer, "Current player should not be null.");
            Assert.AreEqual("Alice", _session.CurrentPlayer.Name);

            // We expect the balance to be: 100 (deposit) - 10 (bet) + 20 (win, since our test rule is 2x) = 110
            // To check the real balance, we need to get the private wallet field. This is okay for integration tests.
            var wallet = (IWallet)typeof(Player).GetField("_wallet", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(_session.CurrentPlayer);
            Assert.AreEqual(110m, wallet.Balance);
        }

        [TestMethod]
        public void FullGameFlow_InvalidCommand_ShouldThrowAndNotAffectState()
        {
            // Arrange
            string addPlayerInput = "addplayer Bob";
            string depositInput = "deposit 1000"; // Give the player enough money
            string invalidBetInput = "bet 999";    // Bet is too high

            // Act
            var addPlayerCommand = _parser.Parse(addPlayerInput);
            _executor.Execute(addPlayerCommand, _session);

            var depositCommand = _parser.Parse(depositInput);
            _executor.Execute(depositCommand, _session);

            // Assert
            var exception = Assert.ThrowsException<ArgumentException>(() =>
            {
                var betCommand = _parser.Parse(invalidBetInput);
                _executor.Execute(betCommand, _session);
            });

            // Optionally, check the exception message
            StringAssert.Contains(exception.Message, "Bet must be between");

            // The balance should still be what we deposited.
            var wallet = (IWallet)typeof(Player).GetField("_wallet", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(_session.CurrentPlayer);
            Assert.AreEqual(1000m, wallet.Balance, "Balance should not change after a failed bet.");
        }
    }
}