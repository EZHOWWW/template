namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;

public abstract record LoginResult
{
    private LoginResult() { }

    public sealed record Success(Guid SessionId) : LoginResult;

    public sealed record AccountNotFound : LoginResult;

    public sealed record InvalidPin : LoginResult;
}
