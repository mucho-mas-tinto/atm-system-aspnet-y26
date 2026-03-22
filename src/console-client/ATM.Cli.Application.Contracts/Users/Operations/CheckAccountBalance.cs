namespace ATM.Cli.Application.Contracts.Users.Operations;

public class CheckAccountBalance
{
    public readonly record struct Request();

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(decimal Balance) : Response;

        public sealed record Failure(string Message) : Response;
    }
}