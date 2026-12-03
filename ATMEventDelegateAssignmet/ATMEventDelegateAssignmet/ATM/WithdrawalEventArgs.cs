
namespace ATMEventDelegateAssignment.ATM
{
    public class WithdrawalEventArgs : EventArgs
    {
        public string Message { get; }
        public double Amount { get; }
        public bool IsSuccessful { get; }

        public WithdrawalEventArgs(
            string message,
            double amount,
            bool isSuccessful)
        {
            Message = message;
            Amount = amount;
            IsSuccessful = isSuccessful;
        }
    }
}
