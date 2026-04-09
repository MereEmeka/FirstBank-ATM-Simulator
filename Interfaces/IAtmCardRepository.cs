using FirstBank.ATM.Models;
using System;

namespace FirstBank.ATM.Interfaces
{
    /// <summary>
    /// This interface defines all methods the ATM Card can perform,
    /// but it does not actually execute the methods
    /// </summary>
    public interface IAtmCardRepository
    {
        /// <summary>
        /// This are the two mandatory methods any database we
        /// use must have, the first one is to get the card by
        /// its number and the second one is to update the card information
        /// </summary>
        AtmCard? GetCardByNumber(string cardNumber);
        void UpdateCard(AtmCard card);
    }
}
