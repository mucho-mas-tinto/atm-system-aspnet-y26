using ATM.System.Application.Abstractions.Persistence.Queries;
using ATM.System.Application.Abstractions.Persistence.Repositories;
using ATM.System.Domain.Accounts;
using ATM.System.Domain.Operations;
using ATM.System.Domain.Operations.Types;
using ATM.System.Domain.ValueObjects;
using Npgsql;
using NpgsqlTypes;
using System.Data;
using System.Runtime.CompilerServices;

namespace ATM.System.Infrastructure.Persistence.Repositories;

public class OperationRepository : IOperationRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public OperationRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task AddAsync(IReadOnlyCollection<Operation> operations, CancellationToken cancellationToken)
    {
        const string sql = """
        insert into operations (account_id, type, amount, created_at)
        select account.account_id, source.type, source.amount, source.created_at
        from unnest(:account_numbers, :types, :amounts, :created_ats)
           as source(account_number, type, amount, created_at)
        join accounts account on account.account_number = source.account_number;
        """;

        await using NpgsqlConnection connection = _dataSource.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);

        command
            .AddParameter("account_numbers", operations.Select(x => x.AccountNumber.Value).ToArray())
            .AddParameter("types", operations.Select(x => x.OperationInfo.OperationType.Type).ToArray())
            .AddParameter("amounts", operations.Select(x => x.OperationInfo.Amount.Value).ToArray())
            .AddParameter("created_ats", operations.Select(x => x.OperationInfo.CreatedAt).ToArray());

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateAsync(IReadOnlyCollection<Operation> operations, CancellationToken cancellationToken)
    {
        const string sql = """
        update operations
        set type            = source.operation_type,
            amount          = source.operation_amount,
            created_at      = source.created_at
        from unnest(:operation_ids, :types, :amounts, :created_ats) 
           as source(operation_id, operation_type, operation_amount, created_at)
        where operations.operation_id = source.operation_id
        """;

        await using NpgsqlConnection connection = _dataSource.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);

        command
            .AddParameter("operation_ids", operations.Select(x => x.OperationId.Value).ToArray())
            .AddParameter("types", operations.Select(x => x.OperationInfo.OperationType).ToArray())
            .AddParameter("amounts", operations.Select(x => x.OperationInfo.Amount).ToArray())
            .AddParameter("created_ats", operations.Select(x => x.OperationInfo.CreatedAt).ToArray());

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async IAsyncEnumerable<Operation> QueryAsync(
        OperationQuery query,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        const string sql = """
        select  operation.operation_id,
                account.account_number,
                operation.type,
                operation.amount,
                operation.created_at
        from operations operation
        join accounts account on account.account_id = operation.account_id
        where (cardinality(:account_numbers) = 0 
                   or account.account_number = Any(:account_numbers) )
                   and (:cursor is null or operation.operation_id < :cursor)
        order by operation.operation_id desc
        limit :limit
        """;

        await using NpgsqlConnection connection = _dataSource.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);

        command.AddParameter("account_numbers", query.AccountNumbers);
        command.AddParameter("limit", query.PageSize);
        command.AddNullableParameter("cursor", query.Cursor, NpgsqlDbType.Bigint);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return new Operation(
                new OperationId(reader.GetInt64("operation_id")),
                new AccountNumber(reader.GetString("account_number")),
                new OperationInfo(
                    reader.GetDateTime("created_at"),
                    Map(reader.GetFieldValue<OperationType>("type")),
                    new Money(reader.GetDecimal("amount"))));
        }
    }

    private static IOperationType Map(OperationType type)
    {
        return type switch
        {
            OperationType.Deposit => new DepositOperationType(),
            OperationType.Withdraw => new WithdrawOperationType(),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
        };
    }
}