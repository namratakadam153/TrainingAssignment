
namespace Banking.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }

        // Navigation Properties
        public ICollection<Account> Accounts { get; set; } = new List<Account>();
        public ICollection<Beneficiary> Beneficiaries { get; set; } = new List<Beneficiary>();
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
    }
}
