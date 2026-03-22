using ATM.System.Application.Contracts.Operations.Models;

namespace ATM.System.Application.Contracts.Accounts.Operations;

public class GetOperationHistory
{
    public readonly record struct PageToken(long OperationId);

    public readonly record struct Request(
        Guid SessionId,
        int PageSize,
        PageToken? PageToken = null);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(
            IEnumerable<OperationDto> Operations,
            PageToken? NextPageToken) : Response;

        public sealed record Failure(string Message) : Response;
    }
}