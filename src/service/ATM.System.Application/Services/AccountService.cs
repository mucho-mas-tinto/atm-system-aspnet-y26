using ATM.System.Application.Abstractions.Persistence;
using ATM.System.Application.Abstractions.Persistence.Queries;
using ATM.System.Application.Contracts.Accounts;
using ATM.System.Application.Contracts.Accounts.Operations;
using ATM.System.Application.Contracts.Operations.Models;
using ATM.System.Application.Mapping;
using ATM.System.Domain.Accounts;
using ATM.System.Domain.Operations;
using ATM.System.Domain.Operations.Results;
using ATM.System.Domain.Sessions;
using ATM.System.Domain.ValueObjects;
using System.Transactions;

namespace ATM.System.Application.Services;

public class AccountService : IAccountService
{
    private readonly IPersistenceContext _context;

    public AccountService(IPersistenceContext context)
    {
        _context = context;
    }

    public async Task<DepositMoney.Response> DepositMoney(
        DepositMoney.Request request,
        CancellationToken cancellationToken)
    {
        var sessionQuery = SessionQuery.Build(builder => builder.WithId(request.SessionId));
        Session? session = await _context.Sessions
            .QueryAsync(sessionQuery, cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

        if (session?.SessionInfo is not SessionInfo.UserSessionInfo userSessionInfo)
        {
            return new DepositMoney.Response.Failure("Session not found");
        }

        var accountQuery = AccountQuery.Build(builder => builder.WithId(userSessionInfo.AccountNumber.Value));
        Account? account = await _context.Accounts
            .QueryAsync(accountQuery, cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

        if (account is null)
        {
            return new DepositMoney.Response.Failure("Account not found");
        }

        OperationResult operationResult = account.Deposit(new Money(request.Amount));

        if (operationResult is not OperationResult.Success success)
        {
            return new DepositMoney.Response.Failure("Deposit failed");
        }

        using TransactionScope transaction = CreateTransactionScope();

        await _context.Operations.AddAsync([success.Operation], cancellationToken);
        await _context.Accounts.UpdateAsync([account], cancellationToken);

        transaction.Complete();

        return new DepositMoney.Response.Success(account.MapToDto());
    }

    public async Task<WithdrawMoney.Response> WithdrawMoney(
        WithdrawMoney.Request request,
        CancellationToken cancellationToken)
    {
        var sessionQuery = SessionQuery.Build(builder => builder.WithId(request.SessionId));
        Session? session = await _context.Sessions
            .QueryAsync(sessionQuery, cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

        if (session?.SessionInfo is not SessionInfo.UserSessionInfo userSessionInfo)
        {
            return new WithdrawMoney.Response.Failure("Session not found");
        }

        var accountQuery = AccountQuery.Build(builder => builder.WithId(userSessionInfo.AccountNumber.Value));
        Account? account = await _context.Accounts
            .QueryAsync(accountQuery, cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

        if (account is null)
        {
            return new WithdrawMoney.Response.Failure("Account not found");
        }

        OperationResult operationResult = account.Withdraw(new Money(request.Amount));

        if (operationResult is not OperationResult.Success success)
        {
            return new WithdrawMoney.Response.Failure("Withdraw failed");
        }

        using TransactionScope transaction = CreateTransactionScope();

        await _context.Operations.AddAsync([success.Operation], cancellationToken);
        await _context.Accounts.UpdateAsync([account], cancellationToken);

        transaction.Complete();

        return new WithdrawMoney.Response.Success(account.MapToDto());
    }

    public async Task<CheckAccountBalance.Response> CheckAccountBalance(
        CheckAccountBalance.Request request,
        CancellationToken cancellationToken)
    {
        var sessionQuery = SessionQuery.Build(builder => builder.WithId(request.SessionId));
        Session? session = await _context.Sessions
            .QueryAsync(sessionQuery, cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

        if (session?.SessionInfo is not SessionInfo.UserSessionInfo userSessionInfo)
        {
            return new CheckAccountBalance.Response.Failure("Session not found");
        }

        var accountQuery = AccountQuery.Build(builder => builder
            .WithId(userSessionInfo.AccountNumber.Value));

        Account? account = await _context.Accounts
            .QueryAsync(accountQuery, cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

        if (account is null)
        {
            return new CheckAccountBalance.Response.Failure("Account not found");
        }

        return new CheckAccountBalance.Response.Success(account.Balance.Value);
    }

    public async Task<GetOperationHistory.Response> GetOperationHistory(
        GetOperationHistory.Request request,
        CancellationToken cancellationToken)
    {
        var sessionQuery = SessionQuery.Build(builder => builder.WithId(request.SessionId));
        Session? session = await _context.Sessions
            .QueryAsync(sessionQuery, cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

        if (session?.SessionInfo is not SessionInfo.UserSessionInfo userSessionInfo)
        {
            return new GetOperationHistory.Response.Failure("Session not found");
        }

        var accountQuery = AccountQuery.Build(builder => builder.WithId(userSessionInfo.AccountNumber.Value));
        Account? account = await _context.Accounts
            .QueryAsync(accountQuery, cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

        if (account is null)
        {
            return new GetOperationHistory.Response.Failure("Account not found");
        }

        var operationQuery = OperationQuery.Build(builder => builder
            .WithAccountNumber(userSessionInfo.AccountNumber.Value)
            .WithCursor(request.PageToken?.OperationId)
            .WithPageSize(request.PageSize));

        Operation[] operations = await _context.Operations
            .QueryAsync(operationQuery, cancellationToken)
            .ToArrayAsync(cancellationToken);

        IEnumerable<OperationDto> operationDtos = operations.Select(operation => operation.MapToDto());

        GetOperationHistory.PageToken? nextPageToken = operations.Length < request.PageSize
            ? null
            : new GetOperationHistory.PageToken(operations[^1].OperationId.Value);

        return new GetOperationHistory.Response.Success(operationDtos, nextPageToken);
    }

    private static TransactionScope CreateTransactionScope()
    {
        return new TransactionScope(
            TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
            TransactionScopeAsyncFlowOption.Enabled);
    }
}