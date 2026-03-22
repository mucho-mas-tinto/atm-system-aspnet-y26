namespace ATM.Cli.Infrastructure.Clients.Dtos.Responses.OperationHistories;

public record GetOperationHistoryResponseDto(
    IEnumerable<OperationResponseDto> Operations,
    PageTokenDto? NextPageToken);