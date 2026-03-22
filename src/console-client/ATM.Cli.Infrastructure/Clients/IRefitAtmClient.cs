using ATM.Cli.Infrastructure.Clients.Dtos.Requests;
using ATM.Cli.Infrastructure.Clients.Dtos.Responses;
using ATM.Cli.Infrastructure.Clients.Dtos.Responses.OperationHistories;
using Refit;

namespace ATM.Cli.Infrastructure.Clients;

public interface IRefitAtmClient
{
    [Post("/api/session/user")]
    Task<IApiResponse<Guid>> UserLoginAsync(
        [Body] UserLoginRequestDto request,
        CancellationToken cancellationToken);

    [Post("/api/session/admin")]
    Task<IApiResponse<Guid>> AdminLoginAsync(
        [Body] AdminLoginRequestDto request,
        CancellationToken cancellationToken);

    [Post("/api/session/admin/create-account")]
    Task<IApiResponse<CreateAccountResponseDto>> CreateAccountAsync(
        [Body] CreateAccountRequestDto request,
        CancellationToken cancellationToken);

    [Post("/api/session/user/account/deposit")]
    Task<IApiResponse<AccountResponseDto>> DepositAsync(
        [Body] DepositRequestDto request,
        CancellationToken cancellationToken);

    [Post("/api/session/user/account/withdraw")]
    Task<IApiResponse<AccountResponseDto>> WithdrawAsync(
        [Body] WithdrawRequestDto request,
        CancellationToken cancellationToken);

    [Get("/api/session/user/account/check-balance")]
    Task<IApiResponse<decimal>> CheckBalanceAsync(
        [Query] CheckBalanceRequestDto request,
        CancellationToken cancellationToken);

    [Get("/api/session/user/account/get-operation-history")]
    Task<IApiResponse<GetOperationHistoryResponseDto>> GetOperationHistoryAsync(
        [Query] GetOperationHistoryRequestDto request,
        CancellationToken cancellationToken);
}