namespace ATM.System.Domain.Operations.Types;

public class WithdrawOperationType : IOperationType
{
    public OperationType Type { get; } = OperationType.Withdraw;
}