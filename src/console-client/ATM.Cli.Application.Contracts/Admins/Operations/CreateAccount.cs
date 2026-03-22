namespace ATM.Cli.Application.Contracts.Admins.Operations;

public class CreateAccount
{
    public readonly record struct Request(string AccountNumber, string PinCode);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(long AccountId, string AccountNumber, string PinCode) : Response;

        public sealed record Failure(string Message) : Response;
    }
}