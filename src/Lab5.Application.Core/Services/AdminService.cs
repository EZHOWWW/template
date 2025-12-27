using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Repositories;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Services;
using Microsoft.Extensions.Configuration;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Core.Services;

public class AdminService : IAdminService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly string _adminPassword;

    public AdminService(
        ISessionRepository sessionRepository,
        IBankAccountRepository bankAccountRepository,
        IConfiguration configuration)
    {
        _sessionRepository = sessionRepository;
        _bankAccountRepository = bankAccountRepository;
        _adminPassword = configuration["AdminPassword"] ?? throw new InvalidOperationException("Admin password is not configured");
    }

    public async Task<AdminLoginResult> Login(string password)
    {
        if (password != _adminPassword)
        {
            return new AdminLoginResult.InvalidPassword();
        }

        var sessionId = Guid.NewGuid();
        var session = new Session(sessionId, null); // Admin session is not tied to an account
        await _sessionRepository.AddSession(session);

        return new AdminLoginResult.Success(sessionId);
    }

    public Task CreateAccount(long userId, int pin)
    {
        return _bankAccountRepository.AddAccount(userId, pin);
    }
}
