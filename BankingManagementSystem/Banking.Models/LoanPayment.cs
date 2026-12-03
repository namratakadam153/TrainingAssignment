
namespace Banking.Models
{
    public class LoanPayment
    {
        public int LoanPaymentId { get; set; }
        public int LoanId { get; set; }
        public decimal PaymentAmount { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public DateTime DueDate { get; set; }
        public string PaymentStatus { get; set; }

        // Navigation Property
        public Loan Loan { get; set; }
    }
}
