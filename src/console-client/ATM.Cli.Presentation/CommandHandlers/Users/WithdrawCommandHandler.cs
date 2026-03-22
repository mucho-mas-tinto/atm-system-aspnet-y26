using ATM.Cli.Application.Contracts.Users;
using ATM.Cli.Application.Contracts.Users.Operations;
using ATM.Cli.Presentation.Commands.Users;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Diagnostics;

namespace ATM.Cli.Presentation.CommandHandlers.Users;

public class WithdrawCommandHandler : AsyncCommand<WithdrawCommand>
{
    private readonly IUserService _service;

    public WithdrawCommandHandler(IUserService service)
    {
        _service = service;
    }

    public override async Task<int> ExecuteAsync(
        CommandContext context,
        WithdrawCommand settings,
        CancellationToken cancellationToken)
    {
        WithdrawMoney.Response result = await _service.WithdrawMoney(
            new WithdrawMoney.Request(settings.Amount),
            cancellationToken);

        if (result is WithdrawMoney.Response.Success)
        {
            AnsiConsole.MarkupLine("[green]Success![/]");
            return 0;
        }

        if (result is WithdrawMoney.Response.Failure failure)
        {
            AnsiConsole.MarkupLine($"[red]Error occurred: '{failure.Message}'[/]");
            return 1;
        }

        throw new UnreachableException();
    }
}