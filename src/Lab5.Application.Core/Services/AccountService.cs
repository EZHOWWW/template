using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Repositories;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Services;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Core.Services;

public class AccountService : IAccountService
{
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly ITransactionRepository _transactionRepository;

    public AccountService(IBankAccountRepository bankAccountRepository, ITransactionRepository transactionRepository)
    {
        _bankAccountRepository = bankAccountRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<GetBalanceResult> GetBalance(long accountId)
    {
        BankAccount? account = await _bankAccountRepository.FindAccountById(accountId);
        if (account is null)
        {
            return new GetBalanceResult.AccountNotFound();
        }

        return new GetBalanceResult.Success(account.Balance);
    }

    public async Task<WithdrawalResult> Withdraw(long accountId, decimal amount)
    {
        BankAccount? account = await _bankAccountRepository.FindAccountById(accountId);
        if (account is null)
        {
            return new WithdrawalResult.AccountNotFound();
        }

        if (account.Balance < amount)
        {
            return new WithdrawalResult.InsufficientFunds();
        }

        BankAccount updatedAccount = account.Withdrawn(amount);
        await _bankAccountRepository.UpdateAccount(updatedAccount);

        var transaction = new Transaction(accountId, amount, TransactionType.Withdrawal, DateTime.UtcNow);
        await _transactionRepository.AddTransaction(transaction);

        return new WithdrawalResult.Success();
    }

    public async Task Deposit(long accountId, decimal amount)
    {
        BankAccount? account = await _bankAccountRepository.FindAccountById(accountId);
        if (account is null)
        {
            // Or handle error, for now we just exit
            return;
        }

        BankAccount updatedAccount = account.Deposited(amount);
        await _bankAccountRepository.UpdateAccount(updatedAccount);

        var transaction = new Transaction(accountId, amount, TransactionType.Deposit, DateTime.UtcNow);
        await _transactionRepository.AddTransaction(transaction);
    }

    public Task<IEnumerable<Transaction>> GetTransactionHistory(long accountId)
    {
        return _transactionRepository.FindTransactionsByAccountId(accountId);
    }
}
