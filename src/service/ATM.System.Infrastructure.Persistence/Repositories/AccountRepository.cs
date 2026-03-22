using ATM.System.Application.Abstractions.Persistence.Queries;
using ATM.System.Application.Abstractions.Persistence.Repositories;
using ATM.System.Domain.Accounts;
using ATM.System.Domain.ValueObjects;
using Npgsql;
using System.Data;
using System.Runtime.CompilerServices;

namespace ATM.System.Infrastructure.Persistence.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public AccountRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task AddAsync(IReadOnlyCollection<Account> accounts, CancellationToken cancellationToken)
    {
        const string sql = """
        insert into accounts (account_number, account_pin_code, account_balance)
        select * from unnest(:account_numbers, :account_pin_codes, :account_balances)
        returning account_id;
        """;

        await using NpgsqlConnection connection = _dataSource.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);

        command
            .AddParameter("account_numbers", accounts.Select(x => x.AccountNumber.Value).ToArray())
            .AddParameter("account_pin_codes", accounts.Select(x => x.PinCode.Value).ToArray())
            .AddParameter("account_balances", accounts.Select(x => x.Balance.Value).ToArray());

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        var accountList = accounts.ToList();
        int index = 0;

        while (await reader.ReadAsync(cancellationToken))
        {
            long id = reader.GetInt64(0);
            accountList[index].SetAccountId(new AccountId(id));
            index++;
        }
    }

    public async Task UpdateAsync(IReadOnlyCollection<Account> accounts, CancellationToken cancellationToken)
    {
        const string sql = """
        update accounts
        set account_pin_code = source.account_pin_code,
            account_balance  = source.account_balance
        from unnest(:account_numbers, :account_pin_codes, :account_balances) 
           as source(account_number, account_pin_code, account_balance)
        where accounts.account_number = source.account_number
        """;

        await using NpgsqlConnection connection = _dataSource.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);

        command
            .AddParameter("account_numbers", accounts.Select(x => x.AccountNumber.Value).ToArray())
            .AddParameter("account_pin_codes", accounts.Select(x => x.PinCode.Value).ToArray())
            .AddParameter("account_balances", accounts.Select(x => x.Balance.Value).ToArray());

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async IAsyncEnumerable<Account> QueryAsync(
        AccountQuery query,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        const string sql = """
        select accounts.account_id,
               account_number,
               account_pin_code,
               account_balance
        from accounts
        where cardinality(:numbers) = 0 or account_number = Any(:numbers)
        """;

        await using NpgsqlConnection connection = _dataSource.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);

        command.AddParameter("numbers", query.Ids);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return new Account(
                new AccountId(reader.GetInt64("account_id")),
                new AccountNumber(reader.GetString("account_number")),
                new PinCode(reader.GetString("account_pin_code")),
                new Money(reader.GetDecimal("account_balance")));
        }
    }
}