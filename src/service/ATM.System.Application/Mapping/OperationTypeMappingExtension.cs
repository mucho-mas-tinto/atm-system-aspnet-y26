using ATM.System.Application.Contracts.Operations.Models;
using ATM.System.Domain.Operations.Types;

namespace ATM.System.Application.Mapping;

public static class OperationTypeMappingExtension
{
    public static OperationTypeDto MapToDto(this OperationType operationType)
    {
        return operationType switch
        {
            OperationType.Deposit => OperationTypeDto.Deposit,
            OperationType.Withdraw => OperationTypeDto.Withdraw,
            _ => throw new AggregateException("Unsupported operation"),
        };
    }
}