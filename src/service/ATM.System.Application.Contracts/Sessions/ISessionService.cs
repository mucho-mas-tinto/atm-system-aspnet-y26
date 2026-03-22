using ATM.System.Application.Contracts.Sessions.AdminSessions.Operations;
using ATM.System.Application.Contracts.Sessions.UserSessions.Operations;

namespace ATM.System.Application.Contracts.Sessions;

public interface ISessionService
{
    Task<GetAdminSession.Response> GetAdminSession(GetAdminSession.Request request, CancellationToken cancellationToken);

    Task<GetUserSession.Response> GetUserSession(GetUserSession.Request request, CancellationToken cancellationToken);

    Task<CreateAccount.Response> CreateAccount(CreateAccount.Request request, CancellationToken cancellationToken);
}