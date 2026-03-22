using ATM.Cli.Application.Contracts.Admins;
using ATM.Cli.Application.Contracts.Admins.Operations;
using ATM.Cli.Presentation.Commands.Admins;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Diagnostics;

namespace ATM.Cli.Presentation.CommandHandlers.Admins;

public class CreateAccountCommandHandler : AsyncCommand<CreateAccountCommand>
{
    private readonly IAdminService _service;

    public CreateAccountCommandHandler(IAdminService service)
    {
        _service = service;
    }

    public override async Task<int> ExecuteAsync(
        CommandContext context,
        CreateAccountCommand settings,
        CancellationToken cancellationToken)
    {
        CreateAccount.Response result = await _service.CreateAccount(
            new CreateAccount.Request(settings.AccountNumber, settings.PinCode),
            cancellationToken);

        if (result is CreateAccount.Response.Success response)
        {
            AnsiConsole.MarkupLine($"[green]Success! Created account with id {response.AccountId}[/]");
            return 0;
        }

        if (result is CreateAccount.Response.Failure failure)
        {
            AnsiConsole.MarkupLine($"[red]Error occurred: '{failure.Message}'[/]");
            return 1;
        }

        throw new UnreachableException();
    }
}