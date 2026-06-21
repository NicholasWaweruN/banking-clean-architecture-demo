# BankingApp

A console-based banking transaction system built to demonstrate **Clean Architecture**, **SOLID principles**, and common production patterns (Strategy, Dependency Injection, Repository, Rate Limiting) in C#/.NET.

## Overview

BankingApp supports four operations on customer accounts:

- **Deposit** — credit an account
- **Withdrawal** — debit an account (with insufficient-funds protection)
- **Transfer** — move funds between two accounts
- **Balance** — read-only balance inquiry

Data is persisted using EF Core's **InMemory provider** for demo purposes — no real database or migrations required.

## Architecture

The solution follows Clean Architecture's dependency rule: dependencies only point inward, toward the Domain.

```
Domain          → Entities, enums. Depends on nothing.
Application     → Interfaces, DTOs, business logic (strategies, orchestrator). Depends only on Domain.
Infrastructure  → EF Core DbContext, repository implementations, notifications. Depends on Application + Domain.
Presentation    → Composition root — DI wiring, console UI, rate limiting. Depends on all layers.
Shared          → Cross-cutting types (ResponseService<T>). Referenced by every layer.
```

**Dependency check:** delete `Infrastructure` and `Application` still compiles — it only ever talks to interfaces it owns. Delete `Application` and `Infrastructure` breaks, because it implements `Application`'s contracts. That asymmetry is the architecture working as intended.

### Project reference graph

```
Domain          ← (no references)
Application     → Domain
Infrastructure  → Application, Domain
Presentation    → Application, Infrastructure, Domain
```

## Project structure

```
BankingApp.Domain/
├── Entities/        (Customer, Account, Transaction, BaseEntity)
└── Enums/           (TransactionType, AccountType, AccountStatus, ResponseStatus)

BankingApp.Application/
├── Dtos/            (TransactionsDto)
├── Interfaces/      (IAccountRepository, ITransactionRepository, INotification,
│                      ITransactionStrategy, IManageTransactions)
├── Strategies/       (DepositStrategy, WithdrawalStrategy, TransferStrategy, BalanceStrategy)
└── Services/         (ManageTransactions — the orchestrator)

BankingApp.Infrastructure/
├── Persistence/      (BankingDbContext)
├── Repositories/      (AccountRepository, TransactionRepository)
└── Notifications/      (EmailService)

BankingApp.Presentation/
├── Extensions/         (SimpleRateLimiter)
└── Program.cs           (DI composition root, console loop, data seeding)

BankingApp.Shared/
└── ResponseService<T>   (uniform success/failure/info response wrapper)

BankingApp.Tests/
├── TransactionStrategyTests.cs
└── ManageTransactionsTests.cs
```

## SOLID principles demonstrated

| Principle | Where |
|---|---|
| **Single Responsibility** | Each strategy owns one transaction type's rules; `ManageTransactions` only orchestrates and validates; repositories only handle persistence. |
| **Open/Closed** | Adding a new transaction type means adding a new `ITransactionStrategy` implementation and registering it in DI — zero changes to `ManageTransactions`. |
| **Liskov Substitution** | Any `ITransactionStrategy` (or `IAccountRepository`, etc.) can be swapped for another — real implementation or mock — without breaking the caller. |
| **Interface Segregation** | Interfaces are narrow and purpose-specific (`IAccountRepository`, `ITransactionRepository`, `INotification`) rather than one bloated contract. |
| **Dependency Inversion** | `Application` depends only on interfaces it defines; `Infrastructure` implements them. Business logic has zero knowledge of EF Core or the InMemory provider. |

## Design patterns

- **Strategy Pattern** — `ITransactionStrategy` + one concrete class per transaction type, resolved at runtime by `ManageTransactions`. This is the core mechanism proving Open/Closed and runtime polymorphism.
- **Repository Pattern** — `IAccountRepository`/`ITransactionRepository` abstract persistence away from business logic, enabling unit tests without a real database.
- **Dependency Injection** — wired via `Microsoft.Extensions.DependencyInjection` in the Presentation composition root; all dependencies are constructor-injected, nothing is `new()`'d inside business logic.

## Cross-cutting concerns

- **Logging** — `ILogger<T>` injected per class; `ManageTransactions` logs request lifecycle, business outcomes, and unexpected errors with structured parameters.
- **Exception handling** — single try-catch boundary in `ManageTransactions`; strategies let unexpected exceptions bubble up rather than swallowing them locally.
- **Rate limiting** — `SimpleRateLimiter` (sliding-window, per-account) lives in Presentation, checked before any transaction reaches Application. Application has no knowledge it exists.

## Getting started

```bash
dotnet restore
dotnet run --project BankingApp.Presentation
```

On first run, two demo accounts are seeded:

| Account Number | Customer | Starting Balance |
|---|---|---|
| ACC1001 | Nicho Otieno | 5,000 |
| ACC1002 | Jane Wanjiru | 2,000 |

### Console menu

```
1. Deposit  2. Withdraw  3. Transfer  4. Balance  5. Exit
```

## Running tests

```bash
dotnet test
```

Tests mock `IAccountRepository`/`ITransactionRepository`/`INotification` directly — no database, no EF Core involved — demonstrating that the business logic is fully decoupled from persistence.

## Notes on the InMemory database

`UseInMemoryDatabase(...)` is a non-relational, in-process EF Core provider intended for demos and testing — it does not enforce real foreign-key/unique constraints and requires no migrations. Swapping to a production database (e.g., SQL Server) is a single line change in the Presentation composition root:

```csharp
// Demo
opt.UseInMemoryDatabase("BankingAppDb")

// Production
opt.UseSqlServer(connectionString)
```

No other layer needs to change — that's the practical payoff of Dependency Inversion.

## Possible extensions

- Idempotency keys on transfer requests to guard against duplicate submission
- Optimistic concurrency (`RowVersion` + `DbUpdateConcurrencyException` handling)
- JWT-based authentication (architecturally would live in Infrastructure for token mechanics, enforced in Presentation)
- Transaction history listing via `ITransactionRepository.GetByAccountIdAsync`