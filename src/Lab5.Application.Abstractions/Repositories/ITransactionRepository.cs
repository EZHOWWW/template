using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Repositories;

public interface ITransactionRepository
{
    Task AddTransaction(Transaction transaction);

    Task<IEnumerable<Transaction>> FindTransactionsByAccountId(long accountId);
}
