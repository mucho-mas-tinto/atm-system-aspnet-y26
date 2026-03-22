using ATM.Cli.Application.Abstractions.AtmClientUsers.Results;

namespace ATM.Cli.Application.Abstractions.AtmClientUsers.Models;

public record GetOperationHistoryRequest(Guid SessionId, int PageSize, OperationHistoryResult.PageToken? PageToken);