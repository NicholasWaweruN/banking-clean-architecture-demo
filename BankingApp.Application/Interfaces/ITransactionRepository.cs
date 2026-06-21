// Application/Interfaces/ITransactionRepository.cs
using BankingApp.Domain.Models;

namespace BankingApp.Application.Interfaces
{
    public interface ITransactionRepository
    {
        Task AddAsync(Transaction transaction);
        Task<IEnumerable<Transaction>> GetByAccountIdAsync(int accountId);
    }
}