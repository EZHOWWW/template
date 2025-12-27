namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;

public abstract record AdminLoginResult
{
    private AdminLoginResult() { }

    public sealed record Success(Guid SessionId) : AdminLoginResult;

    public sealed record InvalidPassword : AdminLoginResult;
}
