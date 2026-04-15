using FirstBank.ATM.Models;
using System;

namespace FirstBank.ATM.Interfaces;

public interface IAccountRepository
{

    /// <summary>
    /// This manages the Customer's Account
    /// </summary>
    BankAccount? GetAccountById(Guid accountId);

    //Allows searching for an account by its account number
    BankAccount? GetAccountByAccountNumber(string accountNumber);

    /// <summary>
    /// This mannages the Physical ATM Machine's Cash
    /// </summary>
    void UpdateAccount(BankAccount account);
    decimal GetAtmCashReserve();
    void DeductAtmCashReserve(decimal amount);
}

