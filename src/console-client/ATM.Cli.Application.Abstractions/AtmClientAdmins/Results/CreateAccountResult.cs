namespace ATM.Cli.Application.Abstractions.AtmClientAdmins.Results;

public abstract record CreateAccountResult
{
    private CreateAccountResult() { }

    public sealed record Success(long AccountId, string AccountNumber, string PinCode) : CreateAccountResult;

    public sealed record Failure(string Message) : CreateAccountResult;
}