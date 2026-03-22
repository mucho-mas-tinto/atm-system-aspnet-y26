using Spectre.Console.Cli;
using System.ComponentModel;

namespace ATM.Cli.Presentation.Commands.Admins;

public class AdminLoginCommand : CommandSettings
{
    [CommandArgument(0, "<password>")]
    [Description("Admin password")]
    public required string Password { get; init; }
}