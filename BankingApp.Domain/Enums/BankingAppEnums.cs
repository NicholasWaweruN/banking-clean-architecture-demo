using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApp.Domain.Enums
{
    public enum TransactionType
    {
        Deposit = 1,
        Withdrawal = 2,
        Transfer = 3,
        Balance = 4,
        CustomerStatement = 5,
    }

    public enum AccountType
    {
        Savings = 1,
        Current = 2,
        Wallet = 3
    }

    public enum AccountStatus
    {
        Active = 1,
        Frozen = 2,
        Closed = 3
    }

    public enum ResponseStatus
    {
        Failed = 0,
        Success = 1,
        Info = 2
    }
}

