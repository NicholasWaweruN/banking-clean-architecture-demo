using BankingApp.Application.Dtos;
using BankingApp.Application.Shared;
using BankingApp.Domain.Enums;
using BankingApp.Domain.ValueObjects;
namespace BankingApp.Application.Interfaces
{
    namespace BankingApp.Application.Interfaces
    {
        public interface ITransactionStrategy
        {
            TransactionType Type { get; }
            Task<ResponseService<object>> ExecuteAsync(TransactionsDto dto);
        }
    }
}


