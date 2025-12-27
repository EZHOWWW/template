using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Repositories;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Services;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Core.Services;

public class UserService : IUserService
{
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly ISessionRepository _sessionRepository;

    public UserService(IBankAccountRepository bankAccountRepository, ISessionRepository sessionRepository)
    {
        _bankAccountRepository = bankAccountRepository;
        _sessionRepository = sessionRepository;
    }

    public async Task<LoginResult> Login(long accountId, int pin)
    {
        BankAccount? account = await _bankAccountRepository.FindAccountById(accountId);

        if (account is null)
        {
            return new LoginResult.AccountNotFound();
        }

        if (account.Pin != pin)
        {
            return new LoginResult.InvalidPin();
        }

        var sessionId = Guid.NewGuid();
        var session = new Session(sessionId, accountId);
        await _sessionRepository.AddSession(session);

        return new LoginResult.Success(sessionId);
    }
}
