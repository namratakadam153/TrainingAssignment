
namespace Banking.Models
{
    public class AccountType
    {
        public int AccountTypeId { get; set; }
        public string TypeName { get; set; }
        public string Description { get; set; }
        public decimal MinimumBalance { get; set; }
        public decimal InterestRate { get; set; }
        public bool IsActive { get; set; }

        // Navigation Property
        public ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}
