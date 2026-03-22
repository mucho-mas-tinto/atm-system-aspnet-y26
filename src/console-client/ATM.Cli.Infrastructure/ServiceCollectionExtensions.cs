using ATM.Cli.Application.Abstractions;
using ATM.Cli.Application.Abstractions.AtmClientAdmins;
using ATM.Cli.Application.Abstractions.AtmClientUsers;
using ATM.Cli.Infrastructure.Clients;
using ATM.Cli.Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Refit;

namespace ATM.Cli.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection collection,
        IConfiguration configuration)
    {
        collection.AddOptions<AtmApiOptions>()
            .Bind(configuration.GetSection("AtmApi"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        collection
            .AddAtmApiClients()
            .AddAtmClients();

        return collection;
    }

    private static IServiceCollection AddAtmClients(this IServiceCollection collection)
    {
        collection.AddSingleton<IAtmClientUser, AtmClientUser>();
        collection.AddSingleton<IAtmClientAdmin, AtmClientAdmin>();
        collection.AddSingleton<IAtmServiceProvider, AtmServiceProvider>();

        return collection;
    }

    private static IServiceCollection AddAtmApiClients(this IServiceCollection collection)
    {
        collection
            .AddRefitClient<IRefitAtmClient>()
            .ConfigureHttpClient((sp, client) =>
            {
                IOptions<AtmApiOptions> options = sp.GetRequiredService<IOptions<AtmApiOptions>>();
                client.BaseAddress = new Uri(options.Value.BaseUrl);
            });

        return collection;
    }
}