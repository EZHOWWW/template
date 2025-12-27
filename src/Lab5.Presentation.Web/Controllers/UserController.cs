using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Services;
using Itmo.ObjectOrientedProgramming.Lab5.Presentation.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Itmo.ObjectOrientedProgramming.Lab5.Presentation.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        LoginResult result = await _userService.Login(request.AccountId, request.Pin);

        return result switch
        {
            LoginResult.Success success => Ok(success.SessionId),
            LoginResult.AccountNotFound => NotFound("Account not found"),
            LoginResult.InvalidPin => Unauthorized("Invalid PIN"),
            _ => StatusCode(500, "Unexpected error"),
        };
    }
}
