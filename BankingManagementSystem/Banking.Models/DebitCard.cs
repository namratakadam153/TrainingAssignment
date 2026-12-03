
namespace Banking.Models
{
    public class DebitCard
    {
        public int DebitCardId { get; set; }
        public int AccountId { get; set; }
        public string CardNumber { get; set; }
        public string CardHolderName { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string CardStatus { get; set; }
        public bool IsActive { get; set; }

        // Navigation Property
        public Account Account { get; set; }
    }
}
