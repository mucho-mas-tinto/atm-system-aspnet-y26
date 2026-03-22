namespace ATM.Cli.Application.Abstractions.AtmClientAdmins.Results;

public abstract record AdminLoginResult
{
    private AdminLoginResult() { }

    public sealed record Success(Guid SessionId) : AdminLoginResult;

    public sealed record Failure(string Message) : AdminLoginResult;
}