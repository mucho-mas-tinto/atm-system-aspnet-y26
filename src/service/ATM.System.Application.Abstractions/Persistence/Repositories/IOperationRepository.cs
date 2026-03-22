using ATM.System.Domain.Operations;
using OperationQuery = ATM.System.Application.Abstractions.Persistence.Queries.OperationQuery;

namespace ATM.System.Application.Abstractions.Persistence.Repositories;

public interface IOperationRepository
{
    Task AddAsync(IReadOnlyCollection<Operation> operations, CancellationToken cancellationToken);

    Task UpdateAsync(IReadOnlyCollection<Operation> operations, CancellationToken cancellationToken);

    IAsyncEnumerable<Operation> QueryAsync(OperationQuery query, CancellationToken cancellationToken);
}