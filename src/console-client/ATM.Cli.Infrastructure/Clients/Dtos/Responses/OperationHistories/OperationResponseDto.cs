namespace ATM.Cli.Infrastructure.Clients.Dtos.Responses.OperationHistories;

public record OperationResponseDto(
    long OperationId,
    long AccountId,
    OperationInfoResponseDto Info);