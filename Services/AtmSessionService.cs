using System;
using FirstBank.ATM.Interfaces;
using FirstBank.ATM.Models;

namespace FirstBank.ATM.Services;

public class AtmSessionService
{
    private readonly IAtmCardRepository _cardRepo;
    private readonly IAccountRepository _accountRepo;

     /// <summary>
     /// This are the session states to see who is currently logged in
     /// </summary>
    public AtmCard? CurrentCard { get; private set; }
    public BankAccount? CurrentAccount { get; private set; }

    public AtmSessionService(IAtmCardRepository cardRepo, IAccountRepository accountRepo)
    {
        _cardRepo = cardRepo;
        _accountRepo = accountRepo;
    }

    public bool Authenticate(string cardNumber, string pin)
    {
        var card = _cardRepo.GetCardByNumber(cardNumber);

        if (card is null)
        {
            return false;
        }

        if (card.isBlocked)
        {
            throw new Exception("Card is blocked. PLease contact your bank.");
        }

        if(!BCrypt.Net.BCrypt.Verify(pin, card.HashedPin))
        {
            card.FailedAttempts++;

            if (card.FailedAttempts >= 3)
            {
                card.isBlocked = true;
            }

            //This saves their mistakes back to the database
            //If it isn't saved then if the user closes and opens the app again,
            //They would have 3 fresh trials.

            _cardRepo.UpdateCard(card);
            throw new Exception($"Invalid PIN. Attempt {card.FailedAttempts} of 3.");
        }

        card.FailedAttempts = 0;
        _cardRepo.UpdateCard(card);

        CurrentCard = card;
        CurrentAccount = _accountRepo.GetAccountById(card.AccountId);

        return true;
    }

    public void Logout()
    {
        CurrentCard = null;
        CurrentAccount = null;
    }
}

