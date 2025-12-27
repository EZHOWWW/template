namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;

public record Transaction(long AccountId, decimal Amount, TransactionType Type, DateTime Timestamp);
