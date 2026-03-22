namespace ATM.Cli.Infrastructure.Clients.Dtos.Requests;

public record GetOperationHistoryRequestDto(Guid SessionId, int PageSize, long? Cursor);