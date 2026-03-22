namespace ATM.Cli.Infrastructure.Clients.Dtos.Responses.OperationHistories;

public record OperationInfoResponseDto(
    DateTime CreatedAt,
    string OperationType,
    decimal Amount);