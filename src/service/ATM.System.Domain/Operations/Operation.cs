using ATM.System.Domain.Accounts;

namespace ATM.System.Domain.Operations;

public class Operation
{
    public Operation(OperationId id, AccountNumber accountNumber, OperationInfo info)
    {
        OperationId = id;
        AccountNumber = accountNumber;
        OperationInfo = info;
    }

    public OperationId OperationId { get; }

    public AccountNumber AccountNumber { get; }

    public OperationInfo OperationInfo { get; }
}