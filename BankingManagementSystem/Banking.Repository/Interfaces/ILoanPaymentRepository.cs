using Banking.Models;

namespace Banking.Repository.Interfaces
{
    public interface ILoanPaymentRepository
    {
        Task<IEnumerable<LoanPayment>> GetAllLoanPaymentsAsync();
        Task<LoanPayment?> GetLoanPaymentByIdAsync(int id);
        Task AddLoanPaymentAsync(LoanPayment loanPayment);
        Task UpdateLoanPaymentAsync(LoanPayment loanPayment);
        Task DeleteLoanPaymentAsync(int id);
    }
}
