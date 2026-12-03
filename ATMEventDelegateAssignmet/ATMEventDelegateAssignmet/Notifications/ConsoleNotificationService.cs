
using System;
using ATMEventDelegateAssignment.ATM;

namespace ATMEventDelegateAssignment.Notifications
{
    public class ConsoleNotificationService
    {
        public void DisplayNotification(
            object sender,
            WithdrawalEventArgs e)
        {
            Console.WriteLine("\n[Console Notification]");
            Console.WriteLine(e.Message);
        }
    }
}
