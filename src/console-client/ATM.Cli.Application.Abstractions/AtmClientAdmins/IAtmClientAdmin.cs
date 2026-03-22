using ATM.Cli.Application.Abstractions.AtmClientAdmins.Models;
using ATM.Cli.Application.Abstractions.AtmClientAdmins.Results;

namespace ATM.Cli.Application.Abstractions.AtmClientAdmins;

public interface IAtmClientAdmin
{
    Task<AdminLoginResult> AdminLoginAsync(AdminLoginRequest request, CancellationToken cancellationToken);

    Task<CreateAccountResult> CreateAccountAsync(CreateAccountRequest request, CancellationToken cancellationToken);
}