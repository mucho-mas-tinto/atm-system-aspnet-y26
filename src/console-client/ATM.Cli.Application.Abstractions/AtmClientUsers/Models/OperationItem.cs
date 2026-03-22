namespace ATM.Cli.Application.Abstractions.AtmClientUsers.Models;

public record OperationItem(
    long OperationId,
    DateTime CreatedAt,
    string OperationType,
    decimal Amount);