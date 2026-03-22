using ATM.System.Application.Contracts.Accounts.Models;

namespace ATM.System.Application.Contracts.Sessions.AdminSessions.Operations;

public class CreateAccount
{
    public readonly record struct Request(Guid SessionId, string AccountNumber, string PinCode);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(AccountDto Account) : Response;

        public sealed record Failure(string Message) : Response;
    }
}