using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Services;
using Itmo.ObjectOrientedProgramming.Lab5.Presentation.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Itmo.ObjectOrientedProgramming.Lab5.Presentation.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly ISessionService _sessionService;

    public AdminController(IAdminService adminService, ISessionService sessionService)
    {
        _adminService = adminService;
        _sessionService = sessionService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AdminLoginRequest request)
    {
        AdminLoginResult result = await _adminService.Login(request.Password);

        return result switch
        {
            AdminLoginResult.Success success => Ok(success.SessionId),
            AdminLoginResult.InvalidPassword => Unauthorized("Invalid password"),
            _ => StatusCode(500, "Unexpected error"),
        };
    }

    [HttpPost("accounts")]
    public async Task<IActionResult> CreateAccount([FromHeader(Name = "X-Session-ID")] Guid sessionId, [FromBody] CreateAccountRequest request)
    {
        long? accountId = await _sessionService.GetAccountId(sessionId);
        if (accountId is not null)
        {
            return Forbid("Action is only available for admins");
        }

        await _adminService.CreateAccount(request.UserId, request.Pin);
        return Ok();
    }
}
