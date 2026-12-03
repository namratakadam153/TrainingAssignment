
using ATMEventDelegateAssignment.ATM;

namespace ATMEventDelegateAssignment
{
    public delegate void WithdrawalNotification(
        object sender,
        WithdrawalEventArgs e
    );
}
