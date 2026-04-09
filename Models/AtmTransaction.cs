using System;

namespace FirstBank.ATM.Models;

public class AtmTransaction
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid AccountId { get; init; }
    public decimal Amount { get; init; }
    public TransactionType Type { get; init; }
    public DateTime TimeStamp { get; init; } = DateTime.UtcNow;
    public decimal BalanceAfterTransaction { get; init; }
}
    

