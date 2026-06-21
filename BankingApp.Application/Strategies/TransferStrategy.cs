// Application/Strategies/TransferStrategy.cs
using BankingApp.Application.Dtos;
using BankingApp.Application.Interfaces;
using BankingApp.Application.Interfaces.BankingApp.Application.Interfaces;
using BankingApp.Domain.Enums;
using BankingApp.Domain.Models;
using BankingApp.Domain.ValueObjects;

namespace BankingApp.Application.Strategies
{
    public class TransferStrategy : ITransactionStrategy
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;

        public TransactionType Type => TransactionType.Transfer;

        public TransferStrategy(IAccountRepository accountRepository, ITransactionRepository transactionRepository)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<ResponseService<object>> ExecuteAsync(TransactionsDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ToAccountNumber))
                return ResponseService<object>.Failed("Recipient account number is required");

            var fromAccount = await _accountRepository.GetByAccountNumberAsync(dto.AccountNumber);
            var toAccount = await _accountRepository.GetByAccountNumberAsync(dto.ToAccountNumber);

            if (fromAccount == null || toAccount == null)
                return ResponseService<object>.Failed("One or both accounts not found");

            if (fromAccount.Balance < dto.Amount)
                return ResponseService<object>.Failed("Insufficient funds");

            fromAccount.Balance -= dto.Amount;
            toAccount.Balance += dto.Amount;

            await _accountRepository.UpdateAsync(fromAccount);
            await _accountRepository.UpdateAsync(toAccount);

            var debitTxn = new Transaction
            {
                Credit = 0,
                Debit = dto.Amount,
                TransactionReference = Guid.NewGuid().ToString(),
                AccountId = fromAccount.Id,
                TransactionType = TransactionType.Transfer,
                Narration = $"Transfer to {toAccount.AccountNumber}",
                Channel = "Console"
            };
            var creditTxn = new Transaction
            {
                Credit = dto.Amount,
                Debit = 0,
                TransactionReference = Guid.NewGuid().ToString(),
                AccountId = toAccount.Id,
                TransactionType = TransactionType.Transfer,
                Narration = $"Transfer from {fromAccount.AccountNumber}",
                Channel = "Console"
            };

            await _transactionRepository.AddAsync(debitTxn);
            await _transactionRepository.AddAsync(creditTxn);

            var fromName = $"{fromAccount.Customer.FirstName} {fromAccount.Customer.LastName}";
            var toName = $"{toAccount.Customer.FirstName} {toAccount.Customer.LastName}";

            return ResponseService<object>.Success(
                $"Transfer successful: {fromName} -> {toName}",
                new { debitTxn, creditTxn });
        }
    }
}