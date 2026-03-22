using ATM.Cli.Application.Contracts.Users;
using ATM.Cli.Application.Contracts.Users.Operations;
using ATM.Cli.Presentation.Commands.Users;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Diagnostics;

namespace ATM.Cli.Presentation.CommandHandlers.Users;

public class UserLoginCommandHandler : AsyncCommand<UserLoginCommand>
{
    private readonly IUserService _service;

    public UserLoginCommandHandler(IUserService service)
    {
        _service = service;
    }

    public override async Task<int> ExecuteAsync(
        CommandContext context,
        UserLoginCommand settings,
        CancellationToken cancellationToken)
    {
        UserLogin.Response result = await _service.UserLogin(
            new UserLogin.Request(settings.AccountNumber, settings.PinCode),
            cancellationToken);

        if (result is UserLogin.Response.Success)
        {
            AnsiConsole.MarkupLine("[green]Success![/]");
            return 0;
        }

        if (result is UserLogin.Response.Failure failure)
        {
            AnsiConsole.MarkupLine($"[red]Error occurred: '{failure.Message}'[/]");
            return 1;
        }

        throw new UnreachableException();
    }
}