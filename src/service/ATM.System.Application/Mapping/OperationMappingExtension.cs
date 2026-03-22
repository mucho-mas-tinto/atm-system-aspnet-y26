using ATM.System.Application.Contracts.Operations.Models;
using ATM.System.Domain.Operations;

namespace ATM.System.Application.Mapping;

public static class OperationMappingExtension
{
    public static OperationDto MapToDto(this Operation operation)
        => new OperationDto(
            operation.OperationId.Value,
            operation.AccountNumber.Value,
            new OperationInfoDto(
                operation.OperationInfo.CreatedAt,
                operation.OperationInfo.OperationType.Type.MapToDto(),
                operation.OperationInfo.Amount.Value));
}