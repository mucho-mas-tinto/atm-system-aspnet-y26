namespace ATM.Cli.Application.Abstractions.AtmClientUsers.Results;

public abstract record UserLoginResult
{
    private UserLoginResult() { }

    public sealed record Success(Guid SessionId) : UserLoginResult;

    public sealed record Failure(string Message) : UserLoginResult;
}