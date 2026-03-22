using ATM.System.Application.Abstractions.Persistence;
using ATM.System.Application.Abstractions.Persistence.Queries;
using ATM.System.Application.Contracts.Sessions;
using ATM.System.Application.Contracts.Sessions.AdminSessions.Operations;
using ATM.System.Application.Contracts.Sessions.UserSessions.Operations;
using ATM.System.Application.Mapping;
using ATM.System.Domain.Accounts;
using ATM.System.Domain.Sessions;

namespace ATM.System.Application.Services;

public class SessionService : ISessionService
{
    private readonly IPersistenceContext _context;
    private readonly string _adminPassword;

    public SessionService(IPersistenceContext context, string adminPassword)
    {
        _context = context;
        _adminPassword = adminPassword;
    }

    public async Task<GetAdminSession.Response> GetAdminSession(
        GetAdminSession.Request request,
        CancellationToken cancellationToken)
    {
        if (request.Password != _adminPassword)
        {
            return new GetAdminSession.Response.Failure("Passwords do not match");
        }

        var sessionId = Guid.NewGuid();
        var adminSession = new Session(sessionId, new SessionInfo.AdminSessionInfo());

        await _context.Sessions.AddAsync([adminSession], cancellationToken);

        return new GetAdminSession.Response.Success(sessionId);
    }

    public async Task<GetUserSession.Response> GetUserSession(
        GetUserSession.Request request,
        CancellationToken cancellationToken)
    {
        var accountId = new AccountNumber(request.AccountNumber);
        var accountQuery = AccountQuery.Build(builder => builder.WithId(accountId.Value));
        Account? account = await _context.Accounts
            .QueryAsync(accountQuery, cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

        if (account is null)
        {
            return new GetUserSession.Response.Failure("Account not found");
        }

        if (account.PinCode.Value != request.PinCode)
        {
            return new GetUserSession.Response.Failure("Pin code does not match");
        }

        var sessionId = Guid.NewGuid();
        var session = new Session(sessionId, new SessionInfo.UserSessionInfo(accountId));

        await _context.Sessions.AddAsync([session], cancellationToken);

        return new GetUserSession.Response.Success(session.SessionId);
    }

    public async Task<CreateAccount.Response> CreateAccount(
        CreateAccount.Request request,
        CancellationToken cancellationToken)
    {
        Guid sessionId = request.SessionId;
        var accountId = new AccountNumber(request.AccountNumber);
        var pinCode = new PinCode(request.PinCode);
        var accountQuery = AccountQuery.Build(builder => builder.WithId(accountId.Value));
        var sessionQuery = SessionQuery.Build(builder => builder.WithId(sessionId));

        Session? session = await _context.Sessions
            .QueryAsync(sessionQuery, cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

        if (session?.SessionInfo is not SessionInfo.AdminSessionInfo)
        {
            return new CreateAccount.Response.Failure("There is no admin session");
        }

        Account? account = await _context.Accounts
            .QueryAsync(accountQuery, cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

        if (account is not null)
        {
            return new CreateAccount.Response.Failure("Account exists");
        }

        account = new Account(accountId, pinCode);
        await _context.Accounts.AddAsync([account], cancellationToken);

        return new CreateAccount.Response.Success(account.MapToDto());
    }
}