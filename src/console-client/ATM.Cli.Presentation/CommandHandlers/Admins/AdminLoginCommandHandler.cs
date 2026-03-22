using ATM.Cli.Application.Contracts.Admins;
using ATM.Cli.Application.Contracts.Admins.Operations;
using ATM.Cli.Presentation.Commands.Admins;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Diagnostics;

namespace ATM.Cli.Presentation.CommandHandlers.Admins;

public class AdminLoginCommandHandler : AsyncCommand<AdminLoginCommand>
{
    private readonly IAdminService _service;

    public AdminLoginCommandHandler(IAdminService service)
    {
        _service = service;
    }

    public override async Task<int> ExecuteAsync(
        CommandContext context,
        AdminLoginCommand settings,
        CancellationToken cancellationToken)
    {
        AdminLogin.Response result = await _service.AdminLogin(
            new AdminLogin.Request(settings.Password),
            cancellationToken);

        if (result is AdminLogin.Response.Success)
        {
            AnsiConsole.MarkupLine("[green]Success![/]");
            return 0;
        }

        if (result is AdminLogin.Response.Failure failure)
        {
            AnsiConsole.MarkupLine($"[red]Error occurred: '{failure.Message}'[/]");
            return 1;
        }

        throw new UnreachableException();
    }
}