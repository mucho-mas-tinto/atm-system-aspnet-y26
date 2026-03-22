using ATM.System.Application.Abstractions.Persistence;
using ATM.System.Application.Contracts.Accounts;
using ATM.System.Application.Contracts.Sessions;
using ATM.System.Application.Options;
using ATM.System.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ATM.System.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection collection, IConfiguration configuration)
    {
        collection.AddOptions<AdminOptions>()
            .Bind(configuration.GetSection("AdminSettings"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        collection.AddScoped<ISessionService, SessionService>(provider =>
        {
            IPersistenceContext context = provider.GetRequiredService<IPersistenceContext>();
            AdminOptions adminOptions = provider.GetRequiredService<IOptions<AdminOptions>>().Value;
            return new SessionService(context, adminOptions.Password);
        });

        collection.AddScoped<IAccountService, AccountService>();

        return collection;
    }
}