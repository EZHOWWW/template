using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Repositories;

public interface IBankAccountRepository
{
    Task<BankAccount?> FindAccountById(long id);

    Task UpdateAccount(BankAccount account);

    Task AddAccount(long userId, int pin);
}
