using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Services;
using Microsoft.AspNetCore.Mvc;

namespace Itmo.ObjectOrientedProgramming.Lab5.Presentation.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;
    private readonly ISessionService _sessionService;

    public AccountController(IAccountService accountService, ISessionService sessionService)
    {
        _accountService = accountService;
        _sessionService = sessionService;
    }

    [HttpGet("{sessionId:guid}/balance")]
    public async Task<IActionResult> GetBalance(Guid sessionId)
    {
        long? accountId = await _sessionService.GetAccountId(sessionId);
        if (accountId is null)
        {
            return Unauthorized("Invalid session");
        }

        GetBalanceResult result = await _accountService.GetBalance(accountId.Value);

        return result switch
        {
            GetBalanceResult.Success success => Ok(success.Balance),
            GetBalanceResult.AccountNotFound => NotFound(), // Should not happen if session is valid
            _ => StatusCode(500, "Unexpected error"),
        };
    }

    [HttpPost("{sessionId:guid}/withdraw")]
    public async Task<IActionResult> Withdraw(Guid sessionId, [FromBody] decimal amount)
    {
        long? accountId = await _sessionService.GetAccountId(sessionId);
        if (accountId is null)
        {
            return Unauthorized("Invalid session");
        }

        WithdrawalResult result = await _accountService.Withdraw(accountId.Value, amount);

        return result switch
        {
            WithdrawalResult.Success => Ok(),
            WithdrawalResult.InsufficientFunds => BadRequest("Insufficient funds"),
            WithdrawalResult.AccountNotFound => NotFound(), // Should not happen
            _ => StatusCode(500, "Unexpected error"),
        };
    }

    [HttpPost("{sessionId:guid}/deposit")]
    public async Task<IActionResult> Deposit(Guid sessionId, [FromBody] decimal amount)
    {
        long? accountId = await _sessionService.GetAccountId(sessionId);
        if (accountId is null)
        {
            return Unauthorized("Invalid session");
        }

        await _accountService.Deposit(accountId.Value, amount);
        return Ok();
    }

    [HttpGet("{sessionId:guid}/history")]
    public async Task<ActionResult<IEnumerable<Transaction>>> GetHistory(Guid sessionId)
    {
        long? accountId = await _sessionService.GetAccountId(sessionId);
        if (accountId is null)
        {
            return Unauthorized("Invalid session");
        }

        IEnumerable<Transaction> history = await _accountService.GetTransactionHistory(accountId.Value);
        return Ok(history);
    }
}
