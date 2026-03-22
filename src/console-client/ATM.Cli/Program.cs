using ATM.Cli.Application;
using ATM.Cli.Extensions;
using ATM.Cli.Infrastructure;
using ATM.Cli.Presentation;
using ATM.Cli.Registrars;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using Spectre.Console.Cli;

IConfigurationRoot configuration = new ConfigurationManager()
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

IServiceCollection collection = new ServiceCollection()
    .AddSingleton<IConfiguration>(configuration)
    .AddApplication()
    .AddInfrastructure(configuration)
    .AddPresentation();

var registrar = new CachedTypeRegistrar(collection);

var app = new CommandApp(registrar);

app.AddAdminBranch();
app.AddUserBranch();

while (true)
{
    string input = AnsiConsole.Ask<string>("[green]>[/]");

    if (string.IsNullOrWhiteSpace(input))
    {
        continue;
    }

    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    string[] commandArgs = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    await app.RunAsync(commandArgs);
}