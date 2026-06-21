using BankingApp.Domain.Enums;

namespace BankingApp.Domain.Models
{
    public abstract class BaseEntity
    {
        public int Id { get; set; } // Primary Key
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
        public DateTime? DateModified { get; set; }
    }

    public class Customer : BaseEntity
    {
        public string CustomerCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string NationalId { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public Account AccountId { get; set; } = new Account();
        public ICollection<Account> Accounts { get; set; } = [];
    }

    public class Account : BaseEntity
    {
        public string AccountNumber { get; set; } = string.Empty;
        public int CustomerId { get; set; } // FK -> Customer.Id
        public Customer Customer { get; set; } = null!;
        public decimal Balance { get; set; }
        public AccountType AccountType { get; set; }
        public AccountStatus AccountStatus { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<Transaction> Transactions { get; set; } = [];
    }

    public class Transaction : BaseEntity
    {
        public string TransactionReference { get; set; } = Guid.NewGuid().ToString();
        public int AccountId { get; set; } // FK -> Account.Id
        public Account Account { get; set; } = null!;
        public TransactionType TransactionType { get; set; }
        public decimal Credit { get; set; }
        public decimal Debit { get; set; }
        public string Narration { get; set; } = string.Empty;
        public string Channel { get; set; } = string.Empty;
    }


}