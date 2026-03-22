using ATM.Cli.Application.Abstractions;
using ATM.Cli.Application.Abstractions.AtmClientUsers.Models;
using ATM.Cli.Application.Abstractions.AtmClientUsers.Results;
using ATM.Cli.Application.Contracts.Operations.Models;
using ATM.Cli.Application.Contracts.Users;
using ATM.Cli.Application.Contracts.Users.Operations;
using ATM.Cli.Application.Models;

namespace ATM.Cli.Application.Services;

public class UserService : IUserService
{
    private readonly IAtmServiceProvider _serviceProvider;
    private readonly CurrentSession _session;

    public UserService(CurrentSession session, IAtmServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _session = session;
    }

    public async Task<UserLogin.Response> UserLogin(UserLogin.Request request, CancellationToken cancellationToken)
    {
        UserLoginResult result = await _serviceProvider.Users.UserLoginAsync(
            new UserLoginRequest(
                request.AccountNumber,
                request.PinCode),
            cancellationToken);

        if (result is UserLoginResult.Success success)
        {
            _session.LogIn(success.SessionId);

            return new UserLogin.Response.Success();
        }

        return new UserLogin.Response.Failure("Invalid login account.");
    }

    public async Task<CheckAccountBalance.Response> CheckAccountBalance(
        CheckAccountBalance.Request request,
        CancellationToken cancellationToken)
    {
        if (_session.SessionId is null)
        {
            return new CheckAccountBalance.Response.Failure("Not logged in");
        }

        CheckBalanceResult result = await _serviceProvider.Users.CheckBalanceAsync(
            new CheckBalanceRequest(_session.SessionId.Value),
            cancellationToken);

        if (result is CheckBalanceResult.Success success)
        {
            return new CheckAccountBalance.Response.Success(success.Balance);
        }

        return new CheckAccountBalance.Response.Failure("Check account balance failed.");
    }

    public async Task<GetOperationHistory.Response> GetOperationHistory(
        GetOperationHistory.Request request,
        CancellationToken cancellationToken)
    {
        if (_session.SessionId is null)
        {
            return new GetOperationHistory.Response.Failure("Not logged in");
        }

        OperationHistoryResult.PageToken? nextPageToken = request.PageToken.HasValue
            ? nextPageToken = new OperationHistoryResult.PageToken(request.PageToken.Value.OperationId)
            : null;

        OperationHistoryResult result = await _serviceProvider.Users.GetOperationHistoryAsync(
            new GetOperationHistoryRequest(
                _session.SessionId.Value,
                request.PageSize,
                nextPageToken),
            cancellationToken);

        if (result is OperationHistoryResult.Success success)
        {
            return MapOperationHistory(success);
        }

        return new GetOperationHistory.Response.Failure("Getting operation history failed");
    }

    public async Task<DepositMoney.Response> DepositMoney(
        DepositMoney.Request request,
        CancellationToken cancellationToken)
    {
        if (_session.SessionId is null)
        {
            return new DepositMoney.Response.Failure("Not logged in");
        }

        DepositResult result = await _serviceProvider.Users.DepositAsync(
            new DepositRequest(
                _session.SessionId.Value,
                request.Amount),
            cancellationToken);

        if (result is DepositResult.Success success)
        {
            return new DepositMoney.Response.Success(success.Balance);
        }

        return new DepositMoney.Response.Failure("Deposit failed.");
    }

    public async Task<WithdrawMoney.Response> WithdrawMoney(
        WithdrawMoney.Request request,
        CancellationToken cancellationToken)
    {
        if (_session.SessionId is null)
        {
            return new WithdrawMoney.Response.Failure("Not logged in");
        }

        WithdrawResult result = await _serviceProvider.Users.WithdrawAsync(
            new WithdrawRequest(
                _session.SessionId.Value,
                request.Amount),
            cancellationToken);

        if (result is WithdrawResult.Success success)
        {
            return new WithdrawMoney.Response.Success(success.Balance);
        }

        return new WithdrawMoney.Response.Failure("Withdraw failed.");
    }

    private GetOperationHistory.Response.Success MapOperationHistory(
        OperationHistoryResult.Success success)
    {
        IEnumerable<OperationDto> operations = success.Operations
            .Select(operation => new OperationDto(
                operation.CreatedAt,
                operation.OperationType,
                operation.Amount));

        GetOperationHistory.PageToken? nextPageToken = success.NextCursor.HasValue
            ? nextPageToken = new GetOperationHistory.PageToken(success.NextCursor.Value.OperationId)
            : null;

        return new GetOperationHistory.Response.Success(operations, nextPageToken);
    }
}