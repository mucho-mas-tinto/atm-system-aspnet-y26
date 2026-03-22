using ATM.Cli.Presentation.CommandHandlers.Admins;
using ATM.Cli.Presentation.CommandHandlers.Users;
using Spectre.Console.Cli;

namespace ATM.Cli.Extensions;

public static class CommandAppExtensions
{
    public static CommandApp AddUserBranch(this CommandApp app)
    {
        app.Configure(configuration => configuration.AddBranch(
            "user",
            user =>
            {
                user.AddCommand<UserLoginCommandHandler>("login")
                    .WithDescription("Login as a user");

                user.AddCommand<CheckBalanceCommandHandler>("balance")
                    .WithDescription("Check balance");

                user.AddCommand<GetOperationHistoryCommandHandler>("history")
                    .WithDescription("Get operation history");

                user.AddCommand<DepositCommandHandler>("deposit")
                    .WithDescription("Deposit money");

                user.AddCommand<WithdrawCommandHandler>("withdraw")
                    .WithDescription("Withdraw money");
            }));

        return app;
    }

    public static CommandApp AddAdminBranch(this CommandApp app)
    {
        app.Configure(configuration => configuration.AddBranch(
            "admin",
            admin =>
            {
                admin.AddCommand<AdminLoginCommandHandler>("login")
                    .WithDescription("Login as an admin");

                admin.AddCommand<CreateAccountCommandHandler>("create-account")
                    .WithDescription("Create an account");
            }));

        return app;
    }
}