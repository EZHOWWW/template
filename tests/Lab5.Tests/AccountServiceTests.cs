using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Repositories;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Core.Services;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests;

public class AccountServiceTests
{
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly AccountService _accountService;

    public AccountServiceTests()
    {
        _bankAccountRepository = Substitute.For<IBankAccountRepository>();
        _transactionRepository = Substitute.For<ITransactionRepository>();
        _accountService = new AccountService(_bankAccountRepository, _transactionRepository);
    }

    [Fact]
    public async Task Withdraw_WhenSufficientFunds_ShouldUpdateBalanceAndLogTransaction()
    {
        // Arrange
        long accountId = 1L;
        const int initialBalance = 1000;
        const int withdrawalAmount = 200;
        var account = new BankAccount(accountId, 1, 1234, initialBalance);

        _bankAccountRepository.FindAccountById(accountId).Returns(Task.FromResult<BankAccount?>(account));

        // Act
        WithdrawalResult result = await _accountService.Withdraw(accountId, withdrawalAmount);

        // Assert
        Assert.IsType<WithdrawalResult.Success>(result);
        await _bankAccountRepository.Received(1).UpdateAccount(Arg.Is<BankAccount>(a => a.Balance == initialBalance - withdrawalAmount));
        await _transactionRepository.Received(1).AddTransaction(Arg.Is<Transaction>(t => t.AccountId == accountId && t.Amount == withdrawalAmount && t.Type == TransactionType.Withdrawal));
    }

    [Fact]
    public async Task Withdraw_WhenInsufficientFunds_ShouldReturnError()
    {
        // Arrange
        long accountId = 1L;
        const int initialBalance = 100;
        const int withdrawalAmount = 200;
        var account = new BankAccount(accountId, 1, 1234, initialBalance);

        _bankAccountRepository.FindAccountById(accountId).Returns(Task.FromResult<BankAccount?>(account));

        // Act
        WithdrawalResult result = await _accountService.Withdraw(accountId, withdrawalAmount);

        // Assert
        Assert.IsType<WithdrawalResult.InsufficientFunds>(result);
        await _bankAccountRepository.DidNotReceive().UpdateAccount(Arg.Any<BankAccount>());
        await _transactionRepository.DidNotReceive().AddTransaction(Arg.Any<Transaction>());
    }

    [Fact]
    public async Task Deposit_ShouldUpdateBalanceAndLogTransaction()
    {
        // Arrange
        long accountId = 1L;
        const int initialBalance = 1000;
        const int depositAmount = 200;
        var account = new BankAccount(accountId, 1, 1234, initialBalance);

        _bankAccountRepository.FindAccountById(accountId).Returns(Task.FromResult<BankAccount?>(account));

        // Act
        await _accountService.Deposit(accountId, depositAmount);

        // Assert
        await _bankAccountRepository.Received(1).UpdateAccount(Arg.Is<BankAccount>(a => a.Balance == initialBalance + depositAmount));
        await _transactionRepository.Received(1).AddTransaction(Arg.Is<Transaction>(t => t.AccountId == accountId && t.Amount == depositAmount && t.Type == TransactionType.Deposit));
    }
}
