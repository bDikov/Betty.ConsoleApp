using Betty.Application.Commands;
using Betty.Application.Common;
using Betty.Application.Interfaces;
using System.Globalization;

namespace Betty.Application;

public class RequestParser : IRequestParser
{
    private readonly IPlayerFactory _playerFactory;

    public RequestParser(IPlayerFactory playerFactory)
    {
        _playerFactory = playerFactory;
    }

    public ICommand Parse(string commandLine)
    {
        if (string.IsNullOrWhiteSpace(commandLine))
            throw new ArgumentException(ErrorMessages.CommandCannotBeEmpty);

        var parts = commandLine.Trim().Split(' ');
        var commandName = parts[0].ToLowerInvariant();
        var args = parts.Skip(1).ToArray();

        static decimal ParseAmount(string arg)
        {
            if (decimal.TryParse(arg, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount))
                return amount;
            throw new ArgumentException(string.Format(ErrorMessages.InvalidAmount, arg));
        }

        return commandName switch
        {
            CommandNames.AddPlayer => new AddPlayerCommand(args.FirstOrDefault(), _playerFactory),
            CommandNames.ListPlayers => new ListPlayersCommand(),
            CommandNames.Deposit => new DepositCommand(ParseAmount(args.FirstOrDefault())),
            CommandNames.Withdraw => new WithdrawCommand(ParseAmount(args.FirstOrDefault())),
            CommandNames.Bet => new BetCommand(ParseAmount(args.FirstOrDefault())),
            CommandNames.SwitchPlayer => new SwitchPlayerCommand(args.FirstOrDefault()),
            _ => throw new NotSupportedException(string.Format(ErrorMessages.UnrecognizedCommand, commandName)),
        };
    }
}