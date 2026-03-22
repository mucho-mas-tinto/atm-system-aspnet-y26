namespace ATM.Cli.Application.Abstractions.AtmClientUsers.Results;

public abstract record CheckBalanceResult
{
    protected CheckBalanceResult() { }

    public sealed record Success(decimal Balance) : CheckBalanceResult;

    public sealed record Failure(string Message) : CheckBalanceResult;
}