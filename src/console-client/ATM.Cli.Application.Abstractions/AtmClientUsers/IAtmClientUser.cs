using ATM.Cli.Application.Abstractions.AtmClientUsers.Models;
using ATM.Cli.Application.Abstractions.AtmClientUsers.Results;

namespace ATM.Cli.Application.Abstractions.AtmClientUsers;

public interface IAtmClientUser
{
    Task<UserLoginResult> UserLoginAsync(UserLoginRequest request, CancellationToken cancellationToken);

    Task<CheckBalanceResult> CheckBalanceAsync(CheckBalanceRequest request, CancellationToken cancellationToken);

    Task<DepositResult> DepositAsync(DepositRequest request, CancellationToken cancellationToken);

    Task<WithdrawResult> WithdrawAsync(WithdrawRequest request, CancellationToken cancellationToken);

    Task<OperationHistoryResult> GetOperationHistoryAsync(GetOperationHistoryRequest request, CancellationToken cancellationToken);
}