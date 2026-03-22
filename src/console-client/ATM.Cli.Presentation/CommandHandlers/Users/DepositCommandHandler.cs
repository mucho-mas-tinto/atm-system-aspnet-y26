using ATM.Cli.Application.Contracts.Users;
using ATM.Cli.Application.Contracts.Users.Operations;
using ATM.Cli.Presentation.Commands.Users;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Diagnostics;

namespace ATM.Cli.Presentation.CommandHandlers.Users;

public class DepositCommandHandler : AsyncCommand<DepositCommand>
{
    private readonly IUserService _service;

    public DepositCommandHandler(IUserService service)
    {
        _service = service;
    }

    public override async Task<int> ExecuteAsync(
        CommandContext context,
        DepositCommand settings,
        CancellationToken cancellationToken)
    {
        DepositMoney.Response result = await _service.DepositMoney(
            new DepositMoney.Request(settings.Amount),
            cancellationToken);

        if (result is DepositMoney.Response.Success)
        {
            AnsiConsole.MarkupLine("[green]Success![/]");
            return 0;
        }

        if (result is DepositMoney.Response.Failure failure)
        {
            AnsiConsole.MarkupLine($"[red]Error occurred: '{failure.Message}'[/]");
            return 1;
        }

        throw new UnreachableException();
    }
}