using ATM.Cli.Application.Contracts.Users.Operations;

namespace ATM.Cli.Application.Contracts.Users;

public interface IUserService
{
    Task<UserLogin.Response> UserLogin(UserLogin.Request request, CancellationToken cancellationToken);

    Task<CheckAccountBalance.Response> CheckAccountBalance(CheckAccountBalance.Request request, CancellationToken cancellationToken);

    Task<GetOperationHistory.Response> GetOperationHistory(GetOperationHistory.Request request, CancellationToken cancellationToken);

    Task<DepositMoney.Response> DepositMoney(DepositMoney.Request request, CancellationToken cancellationToken);

    Task<WithdrawMoney.Response> WithdrawMoney(WithdrawMoney.Request request, CancellationToken cancellationToken);
}