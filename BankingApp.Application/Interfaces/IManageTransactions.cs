using BankingApp.Application.Dtos;
using BankingApp.Application.Shared;
using BankingApp.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApp.Application.Interfaces
{
    // Application/Interfaces/IManageTransactions.cs
    namespace BankingApp.Application.Interfaces
    {
        public interface IManageTransactions
        {
            Task<ResponseService<object>> TransactionsAsync(TransactionsDto dto);

        }
    }
}
