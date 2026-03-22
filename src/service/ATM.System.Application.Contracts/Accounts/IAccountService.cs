using ATM.System.Application.Contracts.Accounts.Operations;

namespace ATM.System.Application.Contracts.Accounts;

public interface IAccountService
{
    Task<DepositMoney.Response> DepositMoney(DepositMoney.Request request, CancellationToken cancellationToken);

    Task<WithdrawMoney.Response> WithdrawMoney(WithdrawMoney.Request request, CancellationToken cancellationToken);

    Task<CheckAccountBalance.Response> CheckAccountBalance(CheckAccountBalance.Request request, CancellationToken cancellationToken);

    Task<GetOperationHistory.Response> GetOperationHistory(GetOperationHistory.Request request, CancellationToken cancellationToken);
}