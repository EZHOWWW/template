namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;

public record BankAccount(long Id, long UserId, int Pin, decimal Balance)
{
    public BankAccount Withdrawn(decimal amount)
    {
        return new BankAccount(Id, UserId, Pin, Balance - amount);
    }

    public BankAccount Deposited(decimal amount)
    {
        return new BankAccount(Id, UserId, Pin, Balance + amount);
    }
}
