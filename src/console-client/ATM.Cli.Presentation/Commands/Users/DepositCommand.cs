using Spectre.Console.Cli;
using System.ComponentModel;

namespace ATM.Cli.Presentation.Commands.Users;

public class DepositCommand : CommandSettings
{
    [CommandArgument(0, "<amount>")]
    [Description("Deposit amount")]
    public decimal Amount { get; init; }
}