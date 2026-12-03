
using System;
using ATMEventDelegateAssignment.Notifications;

namespace ATMEventDelegateAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create ATM object
            ATMEventDelegateAssignment.ATM.ATM atm =
                new ATMEventDelegateAssignment.ATM.ATM(10000, 1234);

            // Create notification service objects
            SMSService sms = new SMSService();
            WhatsAppService whatsapp = new WhatsAppService();
            ConsoleNotificationService console =
                new ConsoleNotificationService();

            Console.WriteLine("===== ATM MACHINE =====");

            // Subscription choices
            Console.Write("Subscribe to SMS? (yes/no): ");
            string smsChoice = Console.ReadLine()?.ToLower() ?? "no";

            Console.Write("Subscribe to WhatsApp? (yes/no): ");
            string whatsappChoice =
                Console.ReadLine()?.ToLower() ?? "no";

            // Subscribe services to event
            bool smsSubscribed = smsChoice == "yes";
            bool whatsappSubscribed = whatsappChoice == "yes";

            if (smsSubscribed)
            {
                atm.WithdrawalCompleted += sms.SendSMS;
            }

            if (whatsappSubscribed)
            {
                atm.WithdrawalCompleted += whatsapp.SendWhatsApp;
            }

            // If no service subscribed, use console notification
            if (!smsSubscribed && !whatsappSubscribed)
            {
                atm.WithdrawalCompleted +=
                    console.DisplayNotification;
            }

            Console.Write("\nEnter ATM PIN: ");
            int enteredPin =
                Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter withdrawal amount: ");
            double amount =
                Convert.ToDouble(Console.ReadLine());

            // Perform withdrawal
            atm.Withdraw(enteredPin, amount);

            Console.WriteLine("\nAvailable Balance: Rs." +
                              atm.GetBalance());

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
