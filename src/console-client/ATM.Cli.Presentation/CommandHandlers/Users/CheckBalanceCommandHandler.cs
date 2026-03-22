using ATM.Cli.Application.Contracts.Users;
using ATM.Cli.Application.Contracts.Users.Operations;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Diagnostics;

namespace ATM.Cli.Presentation.CommandHandlers.Users;

public class CheckBalanceCommandHandler : AsyncCommand
{
    private readonly IUserService _service;

    public CheckBalanceCommandHandler(IUserService service)
    {
        _service = service;
    }

    public override async Task<int> ExecuteAsync(CommandContext context, CancellationToken cancellationToken)
    {
        CheckAccountBalance.Response result = await _service.CheckAccountBalance(
            new CheckAccountBalance.Request(),
            cancellationToken);

        if (result is CheckAccountBalance.Response.Success success)
        {
            AnsiConsole.MarkupLine($"[green]Balance: {success.Balance}![/]");
            return 0;
        }

        if (result is CheckAccountBalance.Response.Failure failure)
        {
            AnsiConsole.MarkupLine($"[red]Error occurred: '{failure.Message}'[/]");
            return 1;
        }

        throw new UnreachableException();
    }
}