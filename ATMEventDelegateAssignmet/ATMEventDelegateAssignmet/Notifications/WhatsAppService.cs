
using System;
using ATMEventDelegateAssignment.ATM;

namespace ATMEventDelegateAssignment.Notifications
{
    public class WhatsAppService
    {
        public void SendWhatsApp(
            object sender,
            WithdrawalEventArgs e)
        {
            Console.WriteLine("\n[WhatsApp Notification]");
            Console.WriteLine("WhatsApp sent to customer: " + e.Message);
        }
    }
}
