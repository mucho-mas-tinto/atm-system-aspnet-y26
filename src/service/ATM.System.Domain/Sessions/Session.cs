namespace ATM.System.Domain.Sessions;

public class Session
{
    public Session(Guid sessionId, SessionInfo sessionInfo)
    {
        SessionId = sessionId;
        SessionInfo = sessionInfo;
    }

    public Guid SessionId { get; }

    public SessionInfo SessionInfo { get; }
}