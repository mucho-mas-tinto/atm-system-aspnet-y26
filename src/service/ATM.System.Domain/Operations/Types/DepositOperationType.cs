namespace ATM.System.Domain.Operations.Types;

public class DepositOperationType : IOperationType
{
    public OperationType Type { get; } = OperationType.Deposit;
}