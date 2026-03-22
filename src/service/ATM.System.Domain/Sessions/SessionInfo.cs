using ATM.System.Domain.Accounts;

namespace ATM.System.Domain.Sessions;

public abstract record SessionInfo
{
    private SessionInfo(SessionType sessionType)
    {
        SessionType = sessionType;
    }

    public SessionType SessionType { get; }

    public sealed record UserSessionInfo(AccountNumber AccountNumber) : SessionInfo(SessionType.User);

    public sealed record AdminSessionInfo() : SessionInfo(SessionType.Admin);
}