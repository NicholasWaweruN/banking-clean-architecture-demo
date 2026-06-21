// BankingApp.Tests/TransactionStrategyTests.cs
using BankingApp.Application.Dtos;
using BankingApp.Application.Interfaces;
using BankingApp.Application.Strategies;
using BankingApp.Domain.Enums;
using BankingApp.Domain.Models;
using Moq;
using System.Security.Principal;
using System.Timers;
using Xunit;

namespace BankingApp.Tests
{
    public class TransactionStrategyTests
    {
        private static Account MakeAccount(string accountNumber, decimal balance) => new()
        {
            Id = 1,
            AccountNumber = accountNumber,
            Balance = balance,
            Customer = new Customer { FirstName = "Nicho", LastName = "Otieno" }
        };

        // ---------- DepositStrategy ----------

        [Fact]
        public async Task Deposit_ValidAccount_IncreasesBalanceAndReturnsSuccess()
        {
            var account = MakeAccount("ACC1001", 1000m);

            var accountRepo = new Mock<IAccountRepository>();
            accountRepo.Setup(r => r.GetByAccountNumberAsync("ACC1001")).ReturnsAsync(account);

            var transactionRepo = new Mock<ITransactionRepository>();

            var strategy = new DepositStrategy(accountRepo.Object, transactionRepo.Object);

            var dto = new TransactionsDto { AccountNumber = "ACC1001", Amount = 500m, TransactionType = TransactionType.Deposit };
            var result = await strategy.ExecuteAsync(dto);

            Assert.Equal((int)ResponseStatus.Success, result.Status);
            Assert.Equal(1500m, account.Balance);
            accountRepo.Verify(r => r.UpdateAsync(account), Times.Once);
            transactionRepo.Verify(r => r.AddAsync(It.IsAny<Transaction>()), Times.Once);
        }

        [Fact]
        public async Task Deposit_AccountNotFound_ReturnsFailed()
        {
            var accountRepo = new Mock<IAccountRepository>();
            accountRepo.Setup(r => r.GetByAccountNumberAsync(It.IsAny<string>())).ReturnsAsync((Account?)null);

            var strategy = new DepositStrategy(accountRepo.Object, Mock.Of<ITransactionRepository>());

            var dto = new TransactionsDto { AccountNumber = "BADACC", Amount = 100m, TransactionType = TransactionType.Deposit };
            var result = await strategy.ExecuteAsync(dto);

            Assert.Equal((int)ResponseStatus.Failed, result.Status);
            Assert.Equal("Account not found", result.Message);
        }

        // ---------- WithdrawalStrategy ----------

        [Fact]
        public async Task Withdrawal_SufficientFunds_DecreasesBalanceAndReturnsSuccess()
        {
            var account = MakeAccount("ACC1001", 1000m);

            var accountRepo = new Mock<IAccountRepository>();
            accountRepo.Setup(r => r.GetByAccountNumberAsync("ACC1001")).ReturnsAsync(account);

            var transactionRepo = new Mock<ITransactionRepository>();

            var strategy = new WithdrawalStrategy(accountRepo.Object, transactionRepo.Object);

            var dto = new TransactionsDto { AccountNumber = "ACC1001", Amount = 400m, TransactionType = TransactionType.Withdrawal };
            var result = await strategy.ExecuteAsync(dto);

            Assert.Equal((int)ResponseStatus.Success, result.Status);
            Assert.Equal(600m, account.Balance);
        }

        [Fact]
        public async Task Withdrawal_InsufficientFunds_ReturnsFailedAndDoesNotChangeBalance()
        {
            var account = MakeAccount("ACC1001", 100m);

            var accountRepo = new Mock<IAccountRepository>();
            accountRepo.Setup(r => r.GetByAccountNumberAsync("ACC1001")).ReturnsAsync(account);

            var transactionRepo = new Mock<ITransactionRepository>();

            var strategy = new WithdrawalStrategy(accountRepo.Object, transactionRepo.Object);

            var dto = new TransactionsDto { AccountNumber = "ACC1001", Amount = 500m, TransactionType = TransactionType.Withdrawal };
            var result = await strategy.ExecuteAsync(dto);

            Assert.Equal((int)ResponseStatus.Failed, result.Status);
            Assert.Equal("Insufficient funds", result.Message);
            Assert.Equal(100m, account.Balance); // unchanged
            accountRepo.Verify(r => r.UpdateAsync(It.IsAny<Account>()), Times.Never);
            transactionRepo.Verify(r => r.AddAsync(It.IsAny<Transaction>()), Times.Never);
        }

        // ---------- TransferStrategy ----------

        [Fact]
        public async Task Transfer_SufficientFunds_MovesMoneyBetweenAccounts()
        {
            var fromAccount = MakeAccount("ACC1001", 1000m);
            var toAccount = MakeAccount("ACC1002", 200m);

            var accountRepo = new Mock<IAccountRepository>();
            accountRepo.Setup(r => r.GetByAccountNumberAsync("ACC1001")).ReturnsAsync(fromAccount);
            accountRepo.Setup(r => r.GetByAccountNumberAsync("ACC1002")).ReturnsAsync(toAccount);

            var transactionRepo = new Mock<ITransactionRepository>();

            var strategy = new TransferStrategy(accountRepo.Object, transactionRepo.Object);

            var dto = new TransactionsDto
            {
                AccountNumber = "ACC1001",
                ToAccountNumber = "ACC1002",
                Amount = 300m,
                TransactionType = TransactionType.Transfer
            };

            var result = await strategy.ExecuteAsync(dto);

            Assert.Equal((int)ResponseStatus.Success, result.Status);
            Assert.Equal(700m, fromAccount.Balance);
            Assert.Equal(500m, toAccount.Balance);
            transactionRepo.Verify(r => r.AddAsync(It.IsAny<Transaction>()), Times.Exactly(2)); // debit + credit
        }

        [Fact]
        public async Task Transfer_MissingRecipient_ReturnsFailed()
        {
            var strategy = new TransferStrategy(Mock.Of<IAccountRepository>(), Mock.Of<ITransactionRepository>());

            var dto = new TransactionsDto { AccountNumber = "ACC1001", ToAccountNumber = null, Amount = 100m, TransactionType = TransactionType.Transfer };
            var result = await strategy.ExecuteAsync(dto);

            Assert.Equal((int)ResponseStatus.Failed, result.Status);
            Assert.Equal("Recipient account number is required", result.Message);
        }

        [Fact]
        public async Task Transfer_RecipientNotFound_ReturnsFailed()
        {
            var fromAccount = MakeAccount("ACC1001", 1000m);

            var accountRepo = new Mock<IAccountRepository>();
            accountRepo.Setup(r => r.GetByAccountNumberAsync("ACC1001")).ReturnsAsync(fromAccount);
            accountRepo.Setup(r => r.GetByAccountNumberAsync("BADACC")).ReturnsAsync((Account?)null);

            var strategy = new TransferStrategy(accountRepo.Object, Mock.Of<ITransactionRepository>());

            var dto = new TransactionsDto { AccountNumber = "ACC1001", ToAccountNumber = "BADACC", Amount = 100m, TransactionType = TransactionType.Transfer };
            var result = await strategy.ExecuteAsync(dto);

            Assert.Equal((int)ResponseStatus.Failed, result.Status);
            Assert.Equal("One or both accounts not found", result.Message);
        }
    }
}