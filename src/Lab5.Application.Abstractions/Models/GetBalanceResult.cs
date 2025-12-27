namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;

public abstract record GetBalanceResult
{
    private GetBalanceResult() { }

    public sealed record Success(decimal Balance) : GetBalanceResult;

    public sealed record AccountNotFound : GetBalanceResult;
}
