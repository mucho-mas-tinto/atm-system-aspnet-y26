namespace ATM.System.Application.Contracts.Operations.Models;

public record OperationInfoDto(
    DateTime CreatedAt,
    OperationTypeDto OperationType,
    decimal Amount);