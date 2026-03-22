using Npgsql;
using NpgsqlTypes;
using System.Text.Json;

namespace ATM.System.Infrastructure.Persistence;

public static class NpgsqlExtensions
{
    public static NpgsqlCommand AddParameter<T>(this NpgsqlCommand command, string parameterName, T value)
    {
        var parameter = new NpgsqlParameter<T>(parameterName: parameterName, value: value);
        command.Parameters.Add(parameter);

        return command;
    }

    public static NpgsqlCommand AddParameter<T>(
        this NpgsqlCommand command,
        string parameterName,
        IReadOnlyCollection<T> values)
    {
        var parameter = new NpgsqlParameter(parameterName: parameterName, value: values.ToArray());
        command.Parameters.Add(parameter);
        return command;
    }

    public static NpgsqlCommand AddParameter<T>(
        this NpgsqlCommand command,
        string parameterName,
        IEnumerable<T> values)
    {
        T[] array = values as T[] ?? values.ToArray();
        var parameter = new NpgsqlParameter(parameterName: parameterName, value: array);

        command.Parameters.Add(parameter);

        return command;
    }

    public static NpgsqlCommand AddJsonArrayParameter<T>(
        this NpgsqlCommand command,
        string parameterName,
        IEnumerable<T> values,
        JsonSerializerOptions? options = null)
    {
        string[] serialized = values
            .Select(value => JsonSerializer.Serialize(value, options))
            .ToArray();

        var parameter = new NpgsqlParameter(parameterName: parameterName, value: serialized)
        {
            NpgsqlDbType = NpgsqlDbType.Jsonb | NpgsqlDbType.Array,
        };

        command.Parameters.Add(parameter);
        return command;
    }

    public static NpgsqlCommand AddNullableParameter<T>(
        this NpgsqlCommand command,
        string name,
        T? value,
        NpgsqlDbType dbType) where T : struct
    {
        command.Parameters.Add(new NpgsqlParameter(name, dbType)
        {
            Value = value.HasValue ? value.Value : DBNull.Value,
        });

        return command;
    }
}