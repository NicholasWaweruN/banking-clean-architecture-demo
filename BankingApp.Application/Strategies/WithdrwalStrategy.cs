// Application/Strategies/WithdrawalStrategy.cs
using BankingApp.Application.Dtos;
using BankingApp.Application.Interfaces;
using BankingApp.Application.Interfaces.BankingApp.Application.Interfaces;
using BankingApp.Domain.Enums;
using BankingApp.Domain.Models;
using BankingApp.Domain.ValueObjects;


namespace BankingApp.Application.Strategies
{
    public class WithdrawalStrategy : ITransactionStrategy
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;

        public TransactionType Type => TransactionType.Withdrawal;

        public WithdrawalStrategy(IAccountRepository accountRepository, ITransactionRepository transactionRepository)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<ResponseService<object>> ExecuteAsync(TransactionsDto dto)
        {
            var account = await _accountRepository.GetByAccountNumberAsync(dto.AccountNumber);
            if (account == null)
                return ResponseService<object>.Failed("Account not found");

            if (account.Balance < dto.Amount)
                return ResponseService<object>.Failed("Insufficient funds");

            account.Balance -= dto.Amount;
            await _accountRepository.UpdateAsync(account);

            var transaction = new Transaction
            {
                Credit = 0,
                Debit = dto.Amount,
                TransactionReference = Guid.NewGuid().ToString(),
                AccountId = account.Id,
                TransactionType = TransactionType.Withdrawal,
                Narration = "Withdrawal",
                Channel = "Console"
            };
            await _transactionRepository.AddAsync(transaction);

            var holderName = $"{account.Customer.FirstName} {account.Customer.LastName}";
            return ResponseService<object>.Success(
                $"Withdrawal successful for {holderName}. New balance: {account.Balance}",
                transaction);
        }
    }
}