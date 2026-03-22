using ATM.Cli.Application.Contracts.Admins.Operations;

namespace ATM.Cli.Application.Contracts.Admins;

public interface IAdminService
{
    Task<AdminLogin.Response> AdminLogin(AdminLogin.Request request, CancellationToken cancellationToken);

    Task<CreateAccount.Response> CreateAccount(CreateAccount.Request request, CancellationToken cancellationToken);
}