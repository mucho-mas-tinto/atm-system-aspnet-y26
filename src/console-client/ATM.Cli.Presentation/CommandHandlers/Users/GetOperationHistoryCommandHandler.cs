using ATM.Cli.Application.Contracts.Operations.Models;
using ATM.Cli.Application.Contracts.Users;
using ATM.Cli.Application.Contracts.Users.Operations;
using ATM.Cli.Presentation.Commands.Users;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Diagnostics;

namespace ATM.Cli.Presentation.CommandHandlers.Users;

public class GetOperationHistoryCommandHandler : AsyncCommand<GetOperationHistoryCommand>
{
    private readonly IUserService _service;

    public GetOperationHistoryCommandHandler(IUserService service)
    {
        _service = service;
    }

    public override async Task<int> ExecuteAsync(
        CommandContext context,
        GetOperationHistoryCommand settings,
        CancellationToken cancellationToken)
    {
        GetOperationHistory.PageToken? pageToken = settings.Cursor.HasValue
            ? new GetOperationHistory.PageToken(settings.Cursor.Value)
            : null;

        GetOperationHistory.Response result = await _service.GetOperationHistory(
            new GetOperationHistory.Request(settings.PageSize, pageToken),
            cancellationToken);

        if (result is GetOperationHistory.Response.Success success)
        {
            if (!success.Operation.Any())
            {
                AnsiConsole.MarkupLine("[yellow]Operations not found.[/]");
                return 0;
            }

            var table = new Table();
            table.AddColumn("Created at");
            table.AddColumn("Type");
            table.AddColumn("Amount");

            foreach (OperationDto operation in success.Operation)
            {
                table.AddRow(
                    operation.CreatedAt.ToString(),
                    operation.OperationType.ToString(),
                    operation.Amount.ToString());
            }

            AnsiConsole.Write(table);

            if (success.NextPageToken is not null)
            {
                AnsiConsole.MarkupLine(
                    $"[green]Next page: user history --cursor {success.NextPageToken.Value.OperationId}[/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[yellow]End of history.[/]");
            }

            return 0;
        }

        if (result is GetOperationHistory.Response.Failure failure)
        {
            AnsiConsole.MarkupLine($"[red]Error occurred: '{failure.Message}'[/]");
            return 1;
        }

        throw new UnreachableException();
    }
}