using ATM.System.Domain.Sessions;
using SessionQuery = ATM.System.Application.Abstractions.Persistence.Queries.SessionQuery;

namespace ATM.System.Application.Abstractions.Persistence.Repositories;

public interface ISessionRepository
{
    Task AddAsync(IReadOnlyCollection<Session> sessions, CancellationToken cancellationToken);

    IAsyncEnumerable<Session> QueryAsync(SessionQuery query, CancellationToken cancellationToken);
}