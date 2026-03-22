using Spectre.Console.Cli;
using System.ComponentModel;

namespace ATM.Cli.Presentation.Commands.Users;

public class GetOperationHistoryCommand : CommandSettings
{
    [CommandOption("--page-size")]
    [Description("Number of operations per page")]
    public required int PageSize { get; init; }

    [CommandOption("--cursor")]
    [Description("Last operation ID from previous page")]
    public long? Cursor { get; init; }
}