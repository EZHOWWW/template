namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Services;

public interface ISessionService
{
    Task<long?> GetAccountId(Guid sessionId);
}
