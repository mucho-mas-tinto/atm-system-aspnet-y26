using ATM.Cli.Application.Abstractions;
using ATM.Cli.Application.Abstractions.AtmClientAdmins.Models;
using ATM.Cli.Application.Abstractions.AtmClientAdmins.Results;
using ATM.Cli.Application.Contracts.Admins;
using ATM.Cli.Application.Contracts.Admins.Operations;
using ATM.Cli.Application.Models;

namespace ATM.Cli.Application.Services;

public class AdminService : IAdminService
{
    private readonly IAtmServiceProvider _serviceProvider;
    private readonly CurrentSession _session;

    public AdminService(IAtmServiceProvider serviceProvider, CurrentSession session)
    {
        _serviceProvider = serviceProvider;
        _session = session;
    }

    public async Task<AdminLogin.Response> AdminLogin(AdminLogin.Request request, CancellationToken cancellationToken)
    {
        AdminLoginResult result = await _serviceProvider.Admins.AdminLoginAsync(
            new AdminLoginRequest(request.Password),
            cancellationToken);

        if (result is AdminLoginResult.Success success)
        {
            _session.LogIn(success.SessionId);

            return new AdminLogin.Response.Success();
        }

        return new AdminLogin.Response.Failure("Invalid admin login.");
    }

    public async Task<CreateAccount.Response> CreateAccount(
        CreateAccount.Request request,
        CancellationToken cancellationToken)
    {
        if (_session.SessionId is null)
        {
            return new CreateAccount.Response.Failure("Not logged in");
        }

        CreateAccountResult result = await _serviceProvider.Admins.CreateAccountAsync(
            new CreateAccountRequest(
                _session.SessionId.Value,
                request.AccountNumber,
                request.PinCode),
            cancellationToken);

        if (result is CreateAccountResult.Success success)
        {
            return new CreateAccount.Response.Success(success.AccountId, success.AccountNumber, success.PinCode);
        }

        return new CreateAccount.Response.Failure("Invalid create account.");
    }
}