using Spectre.Console.Cli;
using System.ComponentModel;

namespace ATM.Cli.Presentation.Commands.Users;

public class WithdrawCommand : CommandSettings
{
    [CommandArgument(0, "<amount>")]
    [Description("Withdraw amount")]
    public decimal Amount { get; init; }
}