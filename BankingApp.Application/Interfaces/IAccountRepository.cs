// Application/Interfaces/IAccountRepository.cs
using BankingApp.Domain.Models;

namespace BankingApp.Application.Interfaces
{
    public interface IAccountRepository
    {
        Task<Account?> GetByAccountNumberAsync(string accountNumber);
        Task AddAsync(Account account);
        Task UpdateAsync(Account account);
    }
}