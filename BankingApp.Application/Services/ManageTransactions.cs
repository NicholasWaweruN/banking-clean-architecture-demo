// Application/Services/ManageTransactions.cs
using BankingApp.Application.Dtos;
using BankingApp.Application.Interfaces;
using BankingApp.Application.Interfaces.BankingApp.Application.Interfaces;
using BankingApp.Application.Shared;
using BankingApp.Domain.Enums;
using BankingApp.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace BankingApp.Application.Services
{
    public class ManageTransactions : IManageTransactions
    {
        private readonly IEnumerable<ITransactionStrategy> _strategies;
        private readonly INotification _notification;
        private readonly ILogger<ManageTransactions> _logger;

        public ManageTransactions(
            IEnumerable<ITransactionStrategy> strategies,
            INotification notification,
            ILogger<ManageTransactions> logger)
        {
            _strategies = strategies;
            _notification = notification;
            _logger = logger;
        }

        public async Task<ResponseService<object>> TransactionsAsync(TransactionsDto dto)
        {
            if (dto == null)
            {
                _logger.LogWarning("Received null transaction request");
                return ResponseService<object>.Info("Data is empty");
            }

            if (string.IsNullOrWhiteSpace(dto.AccountNumber))
            {
                _logger.LogWarning("Transaction request missing account number");
                return ResponseService<object>.Info("Account number is required");
            }

            // Balance inquiries don't need a positive amount — everything else does
            if (dto.TransactionType != TransactionType.Balance && dto.Amount <= 0)
            {
                _logger.LogWarning(
                    "Invalid amount {Amount} for {Type} on account {AccountNumber}",
                    dto.Amount, dto.TransactionType, dto.AccountNumber);
                return ResponseService<object>.Info("Amount must be greater than 0");
            }

            var strategy = _strategies.FirstOrDefault(s => s.Type == dto.TransactionType);
            if (strategy == null)
            {
                _logger.LogWarning("No strategy registered for transaction type {Type}", dto.TransactionType);
                return ResponseService<object>.Info("Transaction type not found");
            }

            try
            {
                _logger.LogInformation(
                    "Processing {Type} for account {AccountNumber}, amount {Amount}",
                    dto.TransactionType, dto.AccountNumber, dto.Amount);

                var result = await strategy.ExecuteAsync(dto);

                if (result.Status == (int)ResponseStatus.Success)
                {
                    _logger.LogInformation(
                        "{Type} succeeded for account {AccountNumber}",
                        dto.TransactionType, dto.AccountNumber);

                    // Don't notify on plain balance inquiries — nothing changed
                    if (dto.TransactionType != TransactionType.Balance)
                    {
                        var notifyResult = await _notification.SendAsync(result.Message);
                        if (notifyResult.Status != (int)ResponseStatus.Success)
                        {
                            _logger.LogWarning(
                                "Notification failed for account {AccountNumber} after {Type}",
                                dto.AccountNumber, dto.TransactionType);
                        }
                    }
                }
                else
                {
                    _logger.LogWarning(
                        "{Type} failed for account {AccountNumber}: {Message}",
                        dto.TransactionType, dto.AccountNumber, result.Message);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unhandled error processing {Type} for account {AccountNumber}",
                    dto.TransactionType, dto.AccountNumber);

                return ResponseService<object>.Failed("An unexpected error occurred while processing the transaction");
            }
        }
    }
}