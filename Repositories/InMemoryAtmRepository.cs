using System;
using System.Collections.Generic;
using System.Linq;
using FirstBank.ATM.Interfaces;
using FirstBank.ATM.Models;

namespace FirstBank.ATM.Repositories;

//This implements the two interfaces so it must have all the methods
//defined in the two interfaces 
public class InMemoryAtmRepository : IAtmCardRepository, IAccountRepository
{
    private decimal _atmCashReserve = 5000000m;
    private readonly List<BankAccount> _accounts = new();
    private readonly List<AtmCard> _cards = new();

    public InMemoryAtmRepository()
    {
        var account = new BankAccount
        {
            AccountId = Guid.NewGuid(),
            AccountHolderName = "Mere Chukwueemeka",
            AccountNumber = "0123456789",
            Balance = 250000m
        };

        var card = new AtmCard
        {
            CardNumber = "1111222233334444",
            // The Rule is to never store plain text PINs. It is compulsory to hash part of it
            HashedPin = BCrypt.Net.BCrypt.HashPassword("1234", 12),
            AccountId = account.AccountId
        };

        _accounts.Add(account);
        _cards.Add(card);
    }

    //IAtmCardRepository Methods
    public AtmCard? GetCardByNumber(string cardNumber)
    {
        return _cards.FirstOrDefault(c => c.CardNumber == cardNumber);
    }

    public void UpdateCard(AtmCard card)
    {
        //This is left blank because we are using a list and the card
        //object is a reference type. Any changes made to the card object will be reflected in the list.
    }

    //IAccountRepository Methods
    public BankAccount? GetAccountById(Guid accountId)
    {
        return _accounts.FirstOrDefault(a => a.AccountId == accountId);
    }

    public void UpdateAccount(BankAccount account)
    {
        //Also left blank for the same reason as above
    }

    public decimal GetAtmCashReserve()
    {
        return _atmCashReserve;
    }

    public void DeductAtmCashReserve(decimal amount)
    {
        _atmCashReserve -= amount;
    }
}