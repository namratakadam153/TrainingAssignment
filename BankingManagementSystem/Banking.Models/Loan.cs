
namespace Banking.Models
{
    public class Loan
    {
        public int LoanId { get; set; }
        public int CustomerId { get; set; }
        public string LoanType { get; set; }
        public decimal LoanAmount { get; set; }
        public decimal InterestRate { get; set; }
        public int LoanTenureMonths { get; set; }
        public DateTime ApplicationDate { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string LoanStatus { get; set; }

        // Navigation Properties
        public Customer Customer { get; set; }
        public ICollection<LoanPayment> LoanPayments { get; set; } = new List<LoanPayment>();
    }
}
