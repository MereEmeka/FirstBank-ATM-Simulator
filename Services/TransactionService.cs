using System;
using System.Linq;
using FirstBank.ATM.Interfaces;
using FirstBank.ATM.Models;

namespace FirstBank.ATM.Services;

public class TransactionService
{

    /// <summary>
    /// This illustrates Dependency Injection
    /// </summary>
    private readonly IAccountRepository _accountRepo;

    public TransactionService(IAccountRepository accountRepo)
    {
        _accountRepo = accountRepo;
    }

    public void WithdrawCash(BankAccount account, decimal amount)
    {
        //Minimum Withdrawal
        if (amount < 500m)
            throw new ArgumentException($"Minimum withdrawal amount is {500:N2}");

        //Maximum amount Per Transaction
        if(amount > 150000m)
            throw new ArgumentException($"Maximum withdrawal per transaction is {150000:N2}");

        //Checks for Insufficient Funds
        if (amount > account.Balance)
            throw new ArgumentException("Insufficient Funds. Please check your Balance");

        //Checks if the ATM is empty or if it is dispensing
        if (amount > _accountRepo.GetAtmCashReserve())
            throw new InvalidOperationException("ATM is temporarily unable to dispense this amount");

        //This is the daily Transaction Limit tracking
        decimal todayTotal = account.TransactionHistory

            //This filters the transactions based on two conditions
            //1: It has to be a withdrawal_type transaction
            //2: The transactions must have happened on a specific day, not the time.
            .Where(t => t.Type == TransactionType.Withdrawal && t.TimeStamp.Date == DateTime.UtcNow.Date)

            //This adds up all the amount values filtered from above
            .Sum(t => t.Amount);

        //This adds the day's total + amount because if a customer wants to withdraw it checks if the amount
        //the customer wants to withdraw plus the total amount withdrawn that day exceeds the daily transaction limit
        if (todayTotal + amount > 300000m)
        {
            decimal remaining = 300000m - todayTotal;
            throw new InvalidOperationException($"Daily limit exceeded. You can only withdraw NGN{remaining:N2} more today");
        }

        //This deducts the money from both the user and the physical machine
        account.Balance -= amount;
        _accountRepo.DeductAtmCashReserve(amount);

        //This generates the receipt
        var transaction = new AtmTransaction
        {
            AccountId = account.AccountId,
            Amount = amount,
            Type = TransactionType.Withdrawal,
            BalanceAfterTransaction = account.Balance,
        };

        //Saves the receipt to history
        account.TransactionHistory.Add(transaction);

        //This updates the database
        _accountRepo.UpdateAccount(account);
    }
}
