using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Repositories;

public interface ISessionRepository
{
    Task AddSession(Session session);

    Task<Session?> FindSessionById(Guid sessionId);
}
