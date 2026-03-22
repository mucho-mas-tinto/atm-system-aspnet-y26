using ATM.Cli.Application.Abstractions.AtmClientUsers.Models;

namespace ATM.Cli.Application.Abstractions.AtmClientUsers.Results;

public abstract record OperationHistoryResult
{
    public readonly record struct PageToken(long OperationId);

    private OperationHistoryResult() { }

    public sealed record Success(
        IReadOnlyList<OperationItem> Operations,
        PageToken? NextCursor) : OperationHistoryResult;

    public sealed record Failure(string Message) : OperationHistoryResult;
}