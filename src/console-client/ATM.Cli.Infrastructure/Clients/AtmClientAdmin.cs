using ATM.Cli.Application.Abstractions.AtmClientAdmins;
using ATM.Cli.Application.Abstractions.AtmClientAdmins.Models;
using ATM.Cli.Application.Abstractions.AtmClientAdmins.Results;
using ATM.Cli.Infrastructure.Clients.Dtos.Requests;
using ATM.Cli.Infrastructure.Clients.Dtos.Responses;
using Refit;

namespace ATM.Cli.Infrastructure.Clients;

public class AtmClientAdmin : IAtmClientAdmin
{
    private readonly IRefitAtmClient _api;

    public AtmClientAdmin(IRefitAtmClient api)
    {
        _api = api;
    }

    public async Task<AdminLoginResult> AdminLoginAsync(AdminLoginRequest request, CancellationToken cancellationToken)
    {
        IApiResponse<Guid> response = await _api.AdminLoginAsync(
            new AdminLoginRequestDto(request.Password),
            cancellationToken);

        if (response.IsSuccessStatusCode is false)
        {
            return new AdminLoginResult.Failure("Cannot connect to atm");
        }

        return new AdminLoginResult.Success(response.Content);
    }

    public async Task<CreateAccountResult> CreateAccountAsync(
        CreateAccountRequest request,
        CancellationToken cancellationToken)
    {
        IApiResponse<CreateAccountResponseDto> response = await _api.CreateAccountAsync(
            new CreateAccountRequestDto(request.SessionId, request.AccountNumber, request.PinCode),
            cancellationToken);

        if (response.IsSuccessStatusCode is false || response.Content is null)
        {
            return new CreateAccountResult.Failure("Cannot create account");
        }

        return new CreateAccountResult.Success(response.Content.AccountId, response.Content.AccountNumber, response.Content.PinCode);
    }
}