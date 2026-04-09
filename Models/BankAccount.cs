using System;

namespace FirstBank.ATM.Models;

public class BankAccount
{
    public Guid AccountId { get; init; } = Guid.NewGuid();
    public string AccountHolderName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public decimal Balance { get; set; }

    /// <summary>
    /// This holds all transaction history and only get is added
    /// to prevent external modification of the list, we can only
    /// add transactions to it but not replace the entire list
    /// </summary>
    public List<AtmTransaction> TransactionHistory { get; } = new();
    
}
