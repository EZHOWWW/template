using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Repositories;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DataAccess.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly List<Session> _sessions = new();

    public Task AddSession(Session session)
    {
        _sessions.Add(session);
        return Task.CompletedTask;
    }

    public Task<Session?> FindSessionById(Guid sessionId)
    {
        Session? session = _sessions.FirstOrDefault(s => s.SessionId == sessionId);
        return Task.FromResult(session);
    }
}
