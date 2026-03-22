namespace ATM.Cli.Application.Abstractions.AtmClientUsers.Results;

public abstract record WithdrawResult
{
    private WithdrawResult() { }

    public sealed record Success(decimal Balance) : WithdrawResult;

    public sealed record Failure(string Message) : WithdrawResult;
}