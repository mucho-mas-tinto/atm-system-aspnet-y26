using ATM.Cli.Application.Contracts.Admins;
using ATM.Cli.Application.Contracts.Users;
using ATM.Cli.Application.Models;
using ATM.Cli.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ATM.Cli.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection collection)
    {
        collection.AddSingleton<CurrentSession>();
        collection.AddSingleton<IUserService, UserService>();
        collection.AddSingleton<IAdminService, AdminService>();

        return collection;
    }
}