using ATM.System.Application.Abstractions.Persistence.Queries;
using ATM.System.Domain.Accounts;

namespace ATM.System.Application.Abstractions.Persistence.Repositories;

public interface IAccountRepository
{
    Task AddAsync(IReadOnlyCollection<Account> accounts, CancellationToken cancellationToken);

    Task UpdateAsync(IReadOnlyCollection<Account> accounts, CancellationToken cancellationToken);

    IAsyncEnumerable<Account> QueryAsync(AccountQuery query, CancellationToken cancellationToken);
}