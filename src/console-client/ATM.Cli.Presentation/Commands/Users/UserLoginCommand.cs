using Spectre.Console.Cli;
using System.ComponentModel;

namespace ATM.Cli.Presentation.Commands.Users;

public class UserLoginCommand : CommandSettings
{
    [CommandArgument(0, "<account-id>")]
    [Description("Account ID")]
    public required string AccountNumber { get; init; }

    [CommandArgument(1, "<pin-code>")]
    [Description("Pin code")]
    public required string PinCode { get; init; }
}