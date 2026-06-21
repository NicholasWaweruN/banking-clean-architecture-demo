// Domain/Dtos/TransactionsDto.cs
using BankingApp.Domain.Enums;

namespace BankingApp.Application.Dtos 
{
    public class TransactionsDto
    {
        public string AccountNumber { get; set; } = string.Empty;
        public string? ToAccountNumber { get; set; }
        public decimal Amount { get; set; }
        public TransactionType TransactionType { get; set; }
    }
}