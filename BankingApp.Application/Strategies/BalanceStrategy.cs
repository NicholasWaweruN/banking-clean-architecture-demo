// Application/Strategies/BalanceStrategy.cs
using BankingApp.Application.Dtos;
using BankingApp.Application.Interfaces;
using BankingApp.Application.Interfaces.BankingApp.Application.Interfaces;
using BankingApp.Domain.Enums;
using BankingApp.Domain.ValueObjects;

namespace BankingApp.Application.Strategies
{
    public class BalanceStrategy : ITransactionStrategy
    {
        private readonly IAccountRepository _accountRepository;

        public TransactionType Type => TransactionType.Balance;

        public BalanceStrategy(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public async Task<ResponseService<object>> ExecuteAsync(TransactionsDto dto)
        {
            var account = await _accountRepository.GetByAccountNumberAsync(dto.AccountNumber);
            if (account == null)
                return ResponseService<object>.Failed("Account not found");

            var holderName = $"{account.Customer.FirstName} {account.Customer.LastName}";

            return ResponseService<object>.Success(
                $"Balance for {holderName} ({account.AccountNumber}): {account.Balance}",
                new { account.AccountNumber, account.Balance });
        }
    }
}