using ATM.System.Domain.Operations;
using ATM.System.Domain.Operations.Results;
using ATM.System.Domain.Operations.Types;
using ATM.System.Domain.ValueObjects;

namespace ATM.System.Domain.Accounts;

public class Account
{
    public Account(AccountNumber number, PinCode pinCode)
    {
        AccountNumber = number;
        PinCode = pinCode;
        Balance = new Money(0);
    }

    public Account(AccountId accountId, AccountNumber number, PinCode pinCode, Money balance)
    {
        AccountId = accountId;
        AccountNumber = number;
        PinCode = pinCode;
        Balance = balance;
    }

    public AccountId? AccountId { get; private set; }

    public AccountNumber AccountNumber { get; }

    public PinCode PinCode { get; }

    public Money Balance { get; private set; }

    public OperationResult Withdraw(Money amount)
    {
        var operationType = new WithdrawOperationType();

        if (Balance - amount < 0)
        {
            return new OperationResult.Failure("Insufficient balance");
        }

        Balance -= amount;

        var operationInfo = new OperationInfo(DateTime.Now, operationType, amount);
        var operation = new Operation(OperationId.Default, AccountNumber, operationInfo);

        return new OperationResult.Success(operation);
    }

    public OperationResult Deposit(Money amount)
    {
        var operationType = new DepositOperationType();

        Balance += amount;

        var operationInfo = new OperationInfo(DateTime.Now, operationType, amount);
        var operation = new Operation(OperationId.Default, AccountNumber, operationInfo);

        return new OperationResult.Success(operation);
    }

    public void SetAccountId(AccountId accountId)
    {
        AccountId = accountId;
    }
}