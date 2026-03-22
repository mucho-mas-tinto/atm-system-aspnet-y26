namespace ATM.Cli.Application.Contracts.Users.Operations;

public class WithdrawMoney
{
    public readonly record struct Request(decimal Amount);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(decimal NewBalance) : Response;

        public sealed record Failure(string Message) : Response;
    }
}