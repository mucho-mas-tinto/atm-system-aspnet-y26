namespace ATM.Cli.Application.Contracts.Admins.Operations;

public class AdminLogin
{
    public readonly record struct Request(string Password);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success() : Response;

        public sealed record Failure(string Message) : Response;
    }
}