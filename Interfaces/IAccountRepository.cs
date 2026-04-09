using FirstBank.ATM.Models;
using System;

namespace FirstBank.ATM.Interfaces;

public interface IAccountRepository
{

    /// <summary>
    /// This manages the Customer's Account
    /// </summary>
    BankAccount? GetAccountById(Guid accountId);
    void UpdateAccount(BankAccount account);

    /// <summary>
    /// This mannages the Physical ATM Machine's Cash
    /// </summary>
    decimal GetAtmCashReserve();
    void DeductAtmCashReserve(decimal amount);
}

