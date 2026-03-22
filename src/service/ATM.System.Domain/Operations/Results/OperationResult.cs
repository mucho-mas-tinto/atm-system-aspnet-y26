namespace ATM.System.Domain.Operations.Results;

public abstract record OperationResult
{
    public sealed record Success(Operation Operation) : OperationResult;

    public sealed record Failure(string Message) : OperationResult;
}