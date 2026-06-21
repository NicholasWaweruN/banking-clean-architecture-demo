// Presentation/Program.cs
using BankApp.Presentation.Extensions;
using BankingApp.Application.Dtos;
using BankingApp.Application.Interfaces;
using BankingApp.Application.Interfaces.BankingApp.Application.Interfaces;
using BankingApp.Application.Services;
using BankingApp.Application.Shared;
using BankingApp.Application.Strategies;
using BankingApp.Domain.Enums;
using BankingApp.Domain.Models;
using BankingApp.Infrastructure.Notifications;
using BankingApp.Infrastructure.Persistence;
using BankingApp.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BankApp.Presentation
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var services = new ServiceCollection();

            // Logging
            services.AddLogging(builder => builder.AddConsole().SetMinimumLevel(LogLevel.Information));

            // EF Core InMemory
            services.AddDbContext<BankingDbContext>(opt => opt.UseInMemoryDatabase("BankingAppDb"));

            // Repositories
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();

            // Notification
            services.AddScoped<INotification, EmailService>();

            // Strategies
            services.AddScoped<ITransactionStrategy, DepositStrategy>();
            services.AddScoped<ITransactionStrategy, WithdrawalStrategy>();
            services.AddScoped<ITransactionStrategy, TransferStrategy>();
            services.AddScoped<ITransactionStrategy, BalanceStrategy>();   // <-- was missing

            // Orchestrator
            services.AddScoped<IManageTransactions, ManageTransactions>();

            //
            services.AddSingleton(new SimpleRateLimiter(maxAttempts: 1, window: TimeSpan.FromMinutes(1)));
            var provider = services.BuildServiceProvider();   // registration must happen BEFORE this line
            var rateLimiter = provider.GetRequiredService<SimpleRateLimiter>();

            // Seed data once at startup, in its own scope
            using (var seedScope = provider.CreateScope())
            {
                await SeedData(seedScope.ServiceProvider);
            }

            // Main loop — new scope per transaction, mirrors a real request lifecycle
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== BankingApp ===");
                Console.WriteLine("1. Deposit  2. Withdraw  3. Transfer  4. Balance  5. Exit");
                Console.Write("Choose: ");
                var choice = Console.ReadLine();

                if (choice == "5") break;

                TransactionType? type = choice switch
                {
                    "1" => TransactionType.Deposit,
                    "2" => TransactionType.Withdrawal,
                    "3" => TransactionType.Transfer,
                    "4" => TransactionType.Balance,

                    _ => null
                };

                if (type == null)
                {
                    Console.WriteLine("Invalid option.");
                    continue;
                }

                Console.Write("Account number: ");
                var accountNumber = Console.ReadLine() ?? string.Empty;

                if (!rateLimiter.IsAllowed(accountNumber))
                {
                    var wait = rateLimiter.TimeUntilNextAllowed(accountNumber);
                    Console.WriteLine($"Too many requests for account {accountNumber}. Try again in {wait.TotalSeconds:F0} seconds.");
                    continue;
                }

                string? toAccountNumber = null;
                if (type == TransactionType.Transfer)
                {
                    Console.Write("Recipient account number: ");
                    toAccountNumber = Console.ReadLine();
                }

                decimal amount = 0;
                if (type != TransactionType.Balance)
                {
                    Console.Write("Amount: ");
                    decimal.TryParse(Console.ReadLine(), out amount);
                }

                var dto = new TransactionsDto
                {
                    AccountNumber = accountNumber,
                    ToAccountNumber = toAccountNumber,
                    Amount = amount,
                    TransactionType = type.Value
                };

                using var scope = provider.CreateScope();
                var manage = scope.ServiceProvider.GetRequiredService<IManageTransactions>();
                var result = await manage.TransactionsAsync(dto);

                Console.WriteLine($"[{(ResponseStatus)result.Status}] {result.Message}");
            }
        }

        private static async Task SeedData(IServiceProvider sp)
        {
            var context = sp.GetRequiredService<BankingDbContext>();

            if (await context.Customers.AnyAsync()) return; // already seeded

            var customer1 = new Customer
            {
                CustomerCode = "CUST001",
                FirstName = "Nicho",
                LastName = "Otieno",
                Email = "nicho@example.com",
                PhoneNumber = "0700000001",
                NationalId = "11111111",
                DateOfBirth = new DateTime(1990, 1, 1)
            };

            var customer2 = new Customer
            {
                CustomerCode = "CUST002",
                FirstName = "Jane",
                LastName = "Wanjiru",
                Email = "jane@example.com",
                PhoneNumber = "0700000002",
                NationalId = "22222222",
                DateOfBirth = new DateTime(1992, 5, 5)
            };

            var account1 = new Account
            {
                AccountNumber = "ACC1001",
                Balance = 5000m,
                AccountType = AccountType.Savings,
                AccountStatus = AccountStatus.Active,
                Customer = customer1
            };

            var account2 = new Account
            {
                AccountNumber = "ACC1002",
                Balance = 2000m,
                AccountType = AccountType.Current,
                AccountStatus = AccountStatus.Active,
                Customer = customer2
            };

            await context.Accounts.AddRangeAsync(account1, account2);
            await context.SaveChangesAsync();

            Console.WriteLine("Seeded accounts: ACC1001 (Nicho, 5000), ACC1002 (Jane, 2000)");
        }
    }
}