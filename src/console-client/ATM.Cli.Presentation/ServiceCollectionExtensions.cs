using ATM.Cli.Presentation.CommandHandlers.Admins;
using ATM.Cli.Presentation.CommandHandlers.Users;
using Microsoft.Extensions.DependencyInjection;

namespace ATM.Cli.Presentation;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPresentation(this IServiceCollection collection)
    {
        collection.AddSingleton<AdminLoginCommandHandler>();
        collection.AddSingleton<CreateAccountCommandHandler>();
        collection.AddSingleton<UserLoginCommandHandler>();
        collection.AddSingleton<CheckBalanceCommandHandler>();
        collection.AddSingleton<DepositCommandHandler>();
        collection.AddSingleton<WithdrawCommandHandler>();
        collection.AddSingleton<GetOperationHistoryCommandHandler>();

        return collection;
    }
}