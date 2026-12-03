
namespace Banking.Models
{
    public class Account
    {
        public int AccountId { get; set; }
        public string AccountNumber { get; set; }
        public int CustomerId { get; set; }
        public int BranchId { get; set; }
        public int AccountTypeId { get; set; }
        public decimal Balance { get; set; }
        public DateTime OpeningDate { get; set; }
        public string AccountStatus { get; set; }
        public bool IsActive { get; set; }

        // Navigation Properties
        public Customer Customer { get; set; }
        public Branch Branch { get; set; }
        public AccountType AccountType { get; set; }

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<DebitCard> DebitCards { get; set; } = new List<DebitCard>();
    }
}
