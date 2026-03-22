using ATM.System.Application.Abstractions.Persistence.Repositories;

namespace ATM.System.Application.Abstractions.Persistence;

public interface IPersistenceContext
{
    ISessionRepository Sessions { get; }

    IAccountRepository Accounts { get; }

    IOperationRepository Operations { get; }
}
