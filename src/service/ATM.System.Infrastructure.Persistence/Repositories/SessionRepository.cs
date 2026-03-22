using ATM.System.Application.Abstractions.Persistence.Queries;
using ATM.System.Application.Abstractions.Persistence.Repositories;
using ATM.System.Domain.Sessions;
using Npgsql;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace ATM.System.Infrastructure.Persistence.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly NpgsqlDataSource _dataSource;
    private readonly JsonSerializerOptions _jsonOptions;

    public SessionRepository(NpgsqlDataSource dataSource, JsonSerializerOptions jsonOptions)
    {
        _dataSource = dataSource;
        _jsonOptions = jsonOptions;
    }

    public async Task AddAsync(IReadOnlyCollection<Session> sessions, CancellationToken cancellationToken)
    {
        const string sql = """
        insert into sessions("session_id", "info")
        select * from unnest(:session_ids, :infos);
        """;

        await using NpgsqlConnection connection = _dataSource.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);

        command
            .AddParameter("session_ids", sessions.Select(x => x.SessionId).ToArray())
            .AddJsonArrayParameter("infos", sessions.Select(x => x.SessionInfo).ToArray(), _jsonOptions);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async IAsyncEnumerable<Session> QueryAsync(
        SessionQuery query,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        const string sql = """
        select session_id,
               info
        from sessions
        where cardinality(:ids) = 0 or session_id = Any(:ids);
        """;

        await using NpgsqlConnection connection = _dataSource.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);

        command.AddParameter("ids", query.Ids);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            string json = reader.GetString("info");
            SessionInfo sessionInfo = JsonSerializer.Deserialize<SessionInfo>(json, _jsonOptions)
                                      ?? throw new JsonException();

            yield return new Session(
                reader.GetGuid("session_id"),
                sessionInfo);
        }
    }
}