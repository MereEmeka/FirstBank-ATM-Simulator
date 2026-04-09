using System;

namespace FirstBank.ATM.Models;

    public class AtmCard
    {
        /// <summary>
        /// This are the Immutable properties that cannot be changed after initialization
        /// </summary>
        public string CardNumber { get; init; } = string.Empty;
        public string HashedPin { get; init; } = string.Empty;
        public Guid AccountId { get; init; }

        /// <summary>
        /// This are Mutable properties that can be changed after initialization
        /// </summary>
        public bool isBlocked { get; set; }
        public int FailedAttempts { get; set; }
    }
