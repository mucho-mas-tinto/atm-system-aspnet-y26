namespace ATM.Cli.Application.Models;

public class CurrentSession
{
    public Guid? SessionId { get; private set; }

    public void LogIn(Guid sessionId)
    {
        SessionId = sessionId;
    }
}