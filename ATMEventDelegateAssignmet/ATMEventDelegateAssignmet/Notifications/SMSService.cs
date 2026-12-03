
using System;
using ATMEventDelegateAssignment.ATM;

namespace ATMEventDelegateAssignment.Notifications
{
    public class SMSService
    {
        public void SendSMS(object sender, WithdrawalEventArgs e)
        {
            Console.WriteLine("\n[SMS Notification]");
            Console.WriteLine("SMS sent to customer: " + e.Message);
        }
    }
}
