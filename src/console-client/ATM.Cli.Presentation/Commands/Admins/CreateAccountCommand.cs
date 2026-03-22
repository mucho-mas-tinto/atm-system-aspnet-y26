using Spectre.Console.Cli;
using System.ComponentModel;

namespace ATM.Cli.Presentation.Commands.Admins;

public class CreateAccountCommand : CommandSettings
{
    [CommandArgument(0, "<account-id>")]
    [Description("Account ID")]
    public required string AccountNumber { get; init; }

    [CommandArgument(1, "<pin-code>")]
    [Description("Pin code")]
    public required string PinCode { get; init; }
}