using Betty.Application;
using Betty.Application.Common;
using Betty.Application.Interfaces;

namespace Betty.ConsoleApp.Core
{
    public class Engine : IEngine
    {
        private readonly IReader _reader;
        private readonly IWriter _writer;
        private readonly IRequestParser _parser;
        private readonly IExecutor _executor;
        private readonly GameSession _session;
        private readonly IPlayerFactory _playerFactory;

        public Engine(
            IReader reader,
            IWriter writer,
            IRequestParser parser,
            IExecutor executor,
            GameSession session,
            IPlayerFactory playerFactory)
        {
            _reader = reader;
            _writer = writer;
            _parser = parser;
            _executor = executor;
            _session = session;
            _playerFactory = playerFactory;
        }

        public void Run()
        {
            _writer.WriteLine("Welcome to the Betty Casino!");

            string initialPlayerName = "";
            while (string.IsNullOrWhiteSpace(initialPlayerName))
            {
                _writer.Write("Please, enter your name to begin: ");
                initialPlayerName = _reader.ReadLine();
            }

            try
            {
                var initialPlayer = _playerFactory.CreatePlayer(initialPlayerName);
                _session.AddPlayer(initialPlayer);
                _writer.WriteLine($"\nWelcome, {initialPlayer.Name}! Let's play.");
                _writer.WriteLine(_session.CurrentPlayer.GetCurrentBalance());
            }
            catch (Exception e)
            {
                _writer.WriteLine($"Could not create initial player. ERROR: {e.Message}");
                return;
            }

            _writer.WriteLine("-----------------------------------------");

            while (true)
            {
                try
                {
                    _writer.Write("\nPlease, submit action: ");
                    string input = _reader.ReadLine();

                    if (string.IsNullOrWhiteSpace(input)) continue;
                    if (input.ToLowerInvariant() == CommandNames.Exit) break;

                    ICommand command = _parser.Parse(input);
                    string result = _executor.Execute(command, _session);

                    _writer.WriteLine(result);

                    if (_session.CurrentPlayer != null)
                    {
                        _writer.WriteLine(_session.CurrentPlayer.GetCurrentBalance());
                    }
                }
                catch (Exception e)
                {
                    _writer.WriteLine($"ERROR: {e.Message}");
                }
            }
            _writer.WriteLine("\nThank you for playing. Goodbye!");
        }
    }
}