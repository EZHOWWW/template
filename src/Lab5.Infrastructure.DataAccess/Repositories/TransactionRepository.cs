using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Repositories;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DataAccess.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly List<Transaction> _transactions;

    public TransactionRepository()
    {
        _transactions = new List<Transaction>();
    }

    public Task AddTransaction(Transaction transaction)
    {
        _transactions.Add(transaction);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<Transaction>> FindTransactionsByAccountId(long accountId)
    {
        return Task.FromResult(_transactions.Where(t => t.AccountId == accountId));
    }
}
