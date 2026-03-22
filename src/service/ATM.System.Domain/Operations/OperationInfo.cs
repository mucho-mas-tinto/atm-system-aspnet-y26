using ATM.System.Domain.Operations.Types;
using ATM.System.Domain.ValueObjects;

namespace ATM.System.Domain.Operations;

public class OperationInfo
{
    public OperationInfo(DateTime createdAt, IOperationType operationType, Money amount)
    {
        OperationType = operationType;
        CreatedAt = createdAt;
        Amount = amount;
    }

    public DateTime CreatedAt { get; }

    public IOperationType OperationType { get; }

    public Money Amount { get; }
}