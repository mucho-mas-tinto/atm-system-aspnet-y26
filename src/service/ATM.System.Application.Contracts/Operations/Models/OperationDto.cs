namespace ATM.System.Application.Contracts.Operations.Models;

public record OperationDto(
    long OperationId,
    string AccountNumber,
    OperationInfoDto Info);