using System;
using System.Collections.Generic;
using System.Text;

namespace FirstBank.ATM.Models;

/// <summary>
/// We used the enum to create a set of named constants
/// (values that do not change) that represent the 
///different types of transactions in an ATM Machine
/// </summary>
public enum TransactionType
{
    Withdrawal,
    Deposit,
    BalanceEnquiry,
    Transfer
}