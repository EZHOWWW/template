namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;

public abstract record WithdrawalResult
{
    private WithdrawalResult() { }

    public sealed record Success : WithdrawalResult;

    public sealed record InsufficientFunds : WithdrawalResult;

    public sealed record AccountNotFound : WithdrawalResult;
}
