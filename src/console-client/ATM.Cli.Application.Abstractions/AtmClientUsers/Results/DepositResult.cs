namespace ATM.Cli.Application.Abstractions.AtmClientUsers.Results;

public abstract record DepositResult
{
    private DepositResult() { }

    public sealed record Success(decimal Balance) : DepositResult;

    public sealed record Failure(string Message) : DepositResult;
}