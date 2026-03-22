using ATM.Cli.Application.Abstractions.AtmClientUsers;
using ATM.Cli.Application.Abstractions.AtmClientUsers.Models;
using ATM.Cli.Application.Abstractions.AtmClientUsers.Results;
using ATM.Cli.Infrastructure.Clients.Dtos.Requests;
using ATM.Cli.Infrastructure.Clients.Dtos.Responses;
using ATM.Cli.Infrastructure.Clients.Dtos.Responses.OperationHistories;
using Refit;

namespace ATM.Cli.Infrastructure.Clients;

public class AtmClientUser : IAtmClientUser
{
    private readonly IRefitAtmClient _api;

    public AtmClientUser(IRefitAtmClient api)
    {
        _api = api;
    }

    public async Task<UserLoginResult> UserLoginAsync(
        UserLoginRequest request,
        CancellationToken cancellationToken)
    {
        IApiResponse<Guid> response = await _api.UserLoginAsync(
            new UserLoginRequestDto(request.AccountNumber, request.PinCode),
            cancellationToken);

        if (response.IsSuccessStatusCode is false)
        {
            return new UserLoginResult.Failure("Cannot connect to atm");
        }

        return new UserLoginResult.Success(response.Content);
    }

    public async Task<CheckBalanceResult> CheckBalanceAsync(
        CheckBalanceRequest request,
        CancellationToken cancellationToken)
    {
        IApiResponse<decimal> response = await _api.CheckBalanceAsync(
            new CheckBalanceRequestDto(request.SessionId),
            cancellationToken);

        if (response.IsSuccessStatusCode is false)
        {
            return new CheckBalanceResult.Failure("Cannot check balance");
        }

        return new CheckBalanceResult.Success(response.Content);
    }

    public async Task<DepositResult> DepositAsync(
        DepositRequest request,
        CancellationToken cancellationToken)
    {
        IApiResponse<AccountResponseDto> response = await _api.DepositAsync(
            new DepositRequestDto(request.SessionId, request.Amount),
            cancellationToken);

        if (response.IsSuccessStatusCode is false || response.Content is null)
        {
            return new DepositResult.Failure("Could not deposit.");
        }

        return new DepositResult.Success(response.Content.Balance);
    }

    public async Task<WithdrawResult> WithdrawAsync(
        WithdrawRequest request,
        CancellationToken cancellationToken)
    {
        IApiResponse<AccountResponseDto> response = await _api.WithdrawAsync(
            new WithdrawRequestDto(request.SessionId, request.Amount),
            cancellationToken);

        if (response.IsSuccessStatusCode is false || response.Content is null)
        {
            return new WithdrawResult.Failure("Could not withdraw.");
        }

        return new WithdrawResult.Success(response.Content.Balance);
    }

    public async Task<OperationHistoryResult> GetOperationHistoryAsync(
        GetOperationHistoryRequest request,
        CancellationToken cancellationToken)
    {
        long? cursor = request.PageToken?.OperationId;

        IApiResponse<GetOperationHistoryResponseDto> response = await _api.GetOperationHistoryAsync(
            new GetOperationHistoryRequestDto(request.SessionId, request.PageSize, cursor),
            cancellationToken);

        if (response.IsSuccessStatusCode is false || response.Content is null)
        {
            return new OperationHistoryResult.Failure("Could not get operation history.");
        }

        GetOperationHistoryResponseDto? result = response.Content;

        IReadOnlyList<OperationItem> operations = result.Operations
            .Select(operation => new OperationItem(
                operation.OperationId,
                operation.Info.CreatedAt,
                operation.Info.OperationType,
                operation.Info.Amount))
            .ToList();

        OperationHistoryResult.PageToken? nextCursor = result.NextPageToken is not null
            ? new OperationHistoryResult.PageToken(result.NextPageToken.OperationId)
            : null;

        return new OperationHistoryResult.Success(operations, nextCursor);
    }
}