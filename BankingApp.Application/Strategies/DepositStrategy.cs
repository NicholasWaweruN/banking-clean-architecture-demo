// Application/Strategies/DepositStrategy.cs
using BankingApp.Application.Dtos;
using BankingApp.Application.Interfaces;
using BankingApp.Application.Interfaces.BankingApp.Application.Interfaces;
using BankingApp.Domain.Enums;
using BankingApp.Domain.Models;
using BankingApp.Domain.ValueObjects;


namespace BankingApp.Application.Strategies
{
    public class DepositStrategy : ITransactionStrategy
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;

        public TransactionType Type => TransactionType.Deposit;

        public DepositStrategy(IAccountRepository accountRepository, ITransactionRepository transactionRepository)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<ResponseService<object>> ExecuteAsync(TransactionsDto dto)
        {
           
            var account = await _accountRepository.GetByAccountNumberAsync(dto.AccountNumber);
            if (account == null)
                return ResponseService<object>.Failed("Account not found");

            account.Balance += dto.Amount;
            await _accountRepository.UpdateAsync(account);

            var transaction = new Transaction
            {
                Credit = dto.Amount,
                Debit = 0,
                TransactionReference = Guid.NewGuid().ToString(),
                AccountId = account.Id,
                TransactionType = TransactionType.Deposit,
                Narration = "Deposit",
                Channel = "Console"
            };
            await _transactionRepository.AddAsync(transaction);

            var holderName = $"{account.Customer.FirstName} {account.Customer.LastName}";
            return ResponseService<object>.Success( $"Deposit successful for {holderName}. New balance: {account.Balance}",transaction);
        }
    }
}