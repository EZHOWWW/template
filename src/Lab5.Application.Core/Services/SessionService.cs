using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Repositories;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Services;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Core.Services;

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessionRepository;

    public SessionService(ISessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }

    public async Task<long?> GetAccountId(Guid sessionId)
    {
        Session? session = await _sessionRepository.FindSessionById(sessionId);
        return session?.AccountId;
    }
}
