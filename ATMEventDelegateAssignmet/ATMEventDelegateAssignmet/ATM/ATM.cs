
using System;
using ATMEventDelegateAssignment;

namespace ATMEventDelegateAssignment.ATM
{
    public class ATM
    {
        private double balance;
        private readonly int pin;

        // Event declaration
        public event WithdrawalNotification? WithdrawalCompleted;

        public ATM(double balance, int pin)
        {
            this.balance = balance;
            this.pin = pin;
        }

        public void Withdraw(int enteredPin, double amount)
        {
            bool isSuccessful = false;
            string message;

            if (enteredPin != pin)
            {
                message = "Withdrawal Failed: Invalid ATM PIN.";
            }
            else if (amount <= 0)
            {
                message = "Withdrawal Failed: Invalid amount.";
            }
            else if (amount % 100 != 0)
            {
                message = "Withdrawal Failed: Amount must be in multiples of 100.";
            }
            else if (amount > balance)
            {
                message = "Withdrawal Failed: Insufficient balance.";
            }
            else
            {
                balance -= amount;
                isSuccessful = true;

                message = $"Withdrawal Successful! Rs.{amount} withdrawn. " +
                          $"Remaining Balance: Rs.{balance}";
            }

            Console.WriteLine("\nATM: " + message);

            // Raise event
            OnWithdrawalCompleted(
                new WithdrawalEventArgs(message, amount, isSuccessful)
            );
        }

        protected virtual void OnWithdrawalCompleted(
            WithdrawalEventArgs e)
        {
            if (WithdrawalCompleted != null)
            {
                WithdrawalCompleted?.Invoke(this, e);
            }
            else
            {
                Console.WriteLine("Console Notification: " + e.Message);
            }
        }

        public double GetBalance()
        {
            return balance;
        }
    }
}
