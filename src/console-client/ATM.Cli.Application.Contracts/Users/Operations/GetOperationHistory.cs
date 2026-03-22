using ATM.Cli.Application.Contracts.Operations.Models;

namespace ATM.Cli.Application.Contracts.Users.Operations;

public class GetOperationHistory
{
    public readonly record struct PageToken(long OperationId);

    public readonly record struct Request(
        int PageSize,
        PageToken? PageToken = null);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(IEnumerable<OperationDto> Operation, PageToken? NextPageToken) : Response;

        public sealed record Failure(string Message) : Response;
    }
}