using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Services;

public interface IAccountService
{
    Task<GetBalanceResult> GetBalance(long accountId);

    Task<WithdrawalResult> Withdraw(long accountId, decimal amount);

    Task Deposit(long accountId, decimal amount);

    Task<IEnumerable<Transaction>> GetTransactionHistory(long accountId);
}
