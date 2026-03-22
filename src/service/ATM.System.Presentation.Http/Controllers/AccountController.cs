using ATM.System.Application.Contracts.Accounts;
using ATM.System.Application.Contracts.Accounts.Models;
using ATM.System.Application.Contracts.Accounts.Operations;
using ATM.System.Application.Contracts.Operations.Models;
using ATM.System.Presentation.Http.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ATM.System.Presentation.Http.Controllers;

[ApiController]
[Route("/api/session/user/account")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpGet("check-balance")]
    public async Task<ActionResult<decimal>> CheckAccountBalance(
        [FromQuery] CreateCheckBalanceRequest body,
        CancellationToken cancellationToken)
    {
        if (ModelState.IsValid is false)
        {
            return BadRequest(ModelState);
        }

        var request = new CheckAccountBalance.Request(body.SessionId.Value);
        CheckAccountBalance.Response response = await _accountService.CheckAccountBalance(request, cancellationToken);

        return response switch
        {
            CheckAccountBalance.Response.Success success => Ok(success.Amount),
            CheckAccountBalance.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("deposit")]
    public async Task<ActionResult<AccountDto>> Deposit(
        [FromBody] CreateDepositRequest body,
        CancellationToken cancellationToken)
    {
        if (ModelState.IsValid is false)
        {
            return BadRequest(ModelState);
        }

        var request = new DepositMoney.Request(body.SessionId.Value, body.Amount);
        DepositMoney.Response response = await _accountService.DepositMoney(request, cancellationToken);

        return response switch
        {
            DepositMoney.Response.Success success => Ok(success.Account),
            DepositMoney.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("withdraw")]
    public async Task<ActionResult<AccountDto>> Withdraw(
        [FromBody] CreateWithdrawRequest body,
        CancellationToken cancellationToken)
    {
        if (ModelState.IsValid is false)
        {
            return BadRequest(ModelState);
        }

        var request = new WithdrawMoney.Request(body.SessionId.Value, body.Amount);
        WithdrawMoney.Response response = await _accountService.WithdrawMoney(request, cancellationToken);

        return response switch
        {
            WithdrawMoney.Response.Success success => Ok(success.Account),
            WithdrawMoney.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpGet("get-operation-history")]
    public async Task<ActionResult<IEnumerable<OperationDto>>> GetOperationHistory(
        [FromQuery] CreateGetOperationHistoryRequest body,
        CancellationToken cancellationToken)
    {
        if (ModelState.IsValid is false)
        {
            return BadRequest(ModelState);
        }

        GetOperationHistory.PageToken? pageToken = body.Cursor is not null
            ? new GetOperationHistory.PageToken(body.Cursor.Value)
            : null;

        var request = new GetOperationHistory.Request(body.SessionId.Value, body.PageSize, pageToken);
        GetOperationHistory.Response response = await _accountService.GetOperationHistory(request, cancellationToken);

        return response switch
        {
            GetOperationHistory.Response.Success success => Ok(success),
            GetOperationHistory.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }
}