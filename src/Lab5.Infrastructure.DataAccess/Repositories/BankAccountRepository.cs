using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Repositories;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DataAccess.Repositories;

public class BankAccountRepository : IBankAccountRepository
{
    private readonly List<BankAccount> _accounts;
    private long _lastId = 0;

    public BankAccountRepository()
    {
        _accounts = new List<BankAccount>();
    }

    public Task<BankAccount?> FindAccountById(long id)
    {
        BankAccount? account = _accounts.FirstOrDefault(a => a.Id == id);
        return Task.FromResult(account);
    }

    public Task UpdateAccount(BankAccount account)
    {
        int index = _accounts.FindIndex(a => a.Id == account.Id);
        if (index != -1)
        {
            _accounts[index] = account;
        }

        return Task.CompletedTask;
    }

    public Task AddAccount(long userId, int pin)
    {
        var newAccount = new BankAccount(++_lastId, userId, pin, 0);
        _accounts.Add(newAccount);
        return Task.CompletedTask;
    }
}
