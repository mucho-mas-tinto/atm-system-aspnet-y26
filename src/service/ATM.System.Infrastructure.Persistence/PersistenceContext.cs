using ATM.System.Application.Abstractions.Persistence;
using ATM.System.Application.Abstractions.Persistence.Repositories;

namespace ATM.System.Infrastructure.Persistence;

internal sealed class PersistenceContext : IPersistenceContext
{
    public PersistenceContext(ISessionRepository sessions, IAccountRepository accounts, IOperationRepository operations)
    {
        Sessions = sessions;
        Accounts = accounts;
        Operations = operations;
    }

    public ISessionRepository Sessions { get; }

    public IAccountRepository Accounts { get; }

    public IOperationRepository Operations { get; }
}