using ATM.System.Application.Abstractions.Persistence;
using ATM.System.Application.Abstractions.Persistence.Repositories;
using ATM.System.Domain.Operations.Types;
using ATM.System.Infrastructure.Persistence.Converters;
using ATM.System.Infrastructure.Persistence.Options;
using ATM.System.Infrastructure.Persistence.Repositories;
using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Npgsql;
using System.Text.Json;

namespace ATM.System.Infrastructure.Persistence;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructurePersistence(
        this IServiceCollection collection,
        IConfiguration configuration)
    {
        collection.AddOptions<PostgresOptions>()
            .Bind(configuration.GetSection("Persistence:Postgres"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        collection
            .AddMigrations()
            .AddRepositories()
            .AddJsonConverters()
            .ConfigureNpgsqlDataSource();

        return collection;
    }

    public static async Task RunMigrations(this IServiceProvider serviceProvider)
    {
        await using AsyncServiceScope scope = serviceProvider.CreateAsyncScope();
        IMigrationRunner runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
        runner.MigrateUp();
    }

    private static IServiceCollection AddMigrations(this IServiceCollection collection)
    {
        collection
            .AddFluentMigratorCore()
            .ConfigureRunner(runner => runner
                .AddPostgres()
                .WithGlobalConnectionString(sp =>
                {
                    IOptions<PostgresOptions> options = sp.GetRequiredService<IOptions<PostgresOptions>>();

                    return options.Value.ConnectionString;
                })
                .WithMigrationsIn(typeof(IAssemblyMarker).Assembly));

        return collection;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection collection)
    {
        collection.AddScoped<IPersistenceContext, PersistenceContext>();

        collection.AddSingleton<ISessionRepository, SessionRepository>();
        collection.AddSingleton<IAccountRepository, AccountRepository>();
        collection.AddSingleton<IOperationRepository, OperationRepository>();

        return collection;
    }

    private static IServiceCollection ConfigureNpgsqlDataSource(this IServiceCollection collection)
    {
        collection.AddSingleton<NpgsqlDataSource>(sp =>
        {
            IOptions<PostgresOptions> options = sp.GetRequiredService<IOptions<PostgresOptions>>();

            var dataSourceBuilder = new NpgsqlSlimDataSourceBuilder(options.Value.ConnectionString);
            dataSourceBuilder.EnableArrays();
            dataSourceBuilder.MapEnum<OperationType>(pgName: "operation_type");

            return dataSourceBuilder.Build();
        });

        return collection;
    }

    private static IServiceCollection AddJsonConverters(this IServiceCollection collection)
    {
        collection.AddSingleton(new JsonSerializerOptions
        {
            Converters =
            {
                new AccountNumberJsonConverter(),
                new SessionInfoJsonConverter(),
            },
        });

        return collection;
    }
}