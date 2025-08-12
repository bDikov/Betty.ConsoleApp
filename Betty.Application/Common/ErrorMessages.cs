namespace Betty.Application.Common;

public static class ErrorMessages
{
    public const string CommandCannotBeEmpty = "Command cannot be empty.";
    public const string ProvidePlayerName = "Please provide a name for the new player.";
    public const string ProvideSwitchPlayerName = "Please provide the name of the player to switch to.";
    public const string NoActivePlayer = "No active player. Please 'addplayer [name]' to start.";
    public const string InvalidAmount = "Invalid amount specified: '{0}'";
    public const string UnrecognizedCommand = "The command '{0}' is not recognized.";
    public const string PlayerExists = "Player with name '{0}' already exists.";
    public const string PlayerNotFound = "Player with name '{0}' not found.";
}