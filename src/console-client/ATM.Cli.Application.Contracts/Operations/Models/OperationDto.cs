namespace ATM.Cli.Application.Contracts.Operations.Models;

public record OperationDto(
    DateTime CreatedAt,
    string OperationType,
    decimal Amount);