
namespace Banking.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public string TransactionReference { get; set; }
        public int AccountId { get; set; }
        public string TransactionType { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        // Navigation Property
        public Account Account { get; set; }
    }
}
