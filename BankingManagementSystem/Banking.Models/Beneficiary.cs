
namespace Banking.Models
{
    public class Beneficiary
    {
        public int BeneficiaryId { get; set; }
        public int CustomerId { get; set; }
        public string BeneficiaryName { get; set; }
        public string AccountNumber { get; set; }
        public string IFSCCode { get; set; }
        public string BankName { get; set; }
        public DateTime AddedDate { get; set; }
        public bool IsActive { get; set; }

        // Navigation Property
        public Customer Customer { get; set; }
    }
}
