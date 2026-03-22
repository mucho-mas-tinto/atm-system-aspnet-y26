using ATM.System.Application.Contracts.Accounts.Models;
using ATM.System.Application.Contracts.Sessions;
using ATM.System.Application.Contracts.Sessions.AdminSessions.Operations;
using ATM.System.Application.Contracts.Sessions.UserSessions.Operations;
using ATM.System.Presentation.Http.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ATM.System.Presentation.Http.Controllers;

[ApiController]
[Route("/api/session")]
public sealed class SessionController : ControllerBase
{
    private readonly ISessionService _sessionService;

    public SessionController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPost("admin")]
    public async Task<ActionResult<Guid>> GetAdminSession(
        [FromBody] CreateGetAdminSessionRequest body,
        CancellationToken cancellationToken)
    {
        if (ModelState.IsValid is false)
        {
            return BadRequest(ModelState);
        }

        var request = new GetAdminSession.Request(body.Password);
        GetAdminSession.Response response = await _sessionService.GetAdminSession(request, cancellationToken);

        return response switch
        {
            GetAdminSession.Response.Success success => Ok(success.SessionId),
            GetAdminSession.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("admin/create-account")]
    public async Task<ActionResult<AccountDto>> CreateAccount(
        [FromBody] CreateGetUserAccountRequest body,
        CancellationToken cancellationToken)
    {
        if (ModelState.IsValid is false)
        {
            return BadRequest(ModelState);
        }

        var request = new CreateAccount.Request(body.SessionId, body.AccountNumber, body.PinCode);
        CreateAccount.Response response = await _sessionService.CreateAccount(request, cancellationToken);

        return response switch
        {
            CreateAccount.Response.Success success => Ok(success.Account),
            CreateAccount.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("user")]
    public async Task<ActionResult<Guid>> GetUserSession(
        [FromBody] CreateCreateAccountRequest body,
        CancellationToken cancellationToken)
    {
        if (ModelState.IsValid is false)
        {
            return BadRequest(ModelState);
        }

        var request = new GetUserSession.Request(body.AccountNumber, body.PinCode);
        GetUserSession.Response response = await _sessionService.GetUserSession(request, cancellationToken);

        return response switch
        {
            GetUserSession.Response.Success success => Ok(success.SessionId),
            GetUserSession.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }
}