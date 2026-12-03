using Banking.DAL;
using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Banking.Repository.Implementations
{
    public class LoanPaymentRepository : ILoanPaymentRepository
    {
        private readonly BankingDbContext _context;

        public LoanPaymentRepository(BankingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LoanPayment>> GetAllLoanPaymentsAsync()
        {
            return await _context.LoanPayments
                .Include(payment => payment.Loan)
                    .ThenInclude(loan => loan.Customer)
                .ToListAsync();
        }

        public async Task<LoanPayment?> GetLoanPaymentByIdAsync(int id)
        {
            return await _context.LoanPayments
                .Include(payment => payment.Loan)
                    .ThenInclude(loan => loan.Customer)
                .FirstOrDefaultAsync(payment => payment.LoanPaymentId == id);
        }

        public async Task AddLoanPaymentAsync(LoanPayment loanPayment)
        {
            await _context.LoanPayments.AddAsync(loanPayment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateLoanPaymentAsync(LoanPayment loanPayment)
        {
            _context.LoanPayments.Update(loanPayment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteLoanPaymentAsync(int id)
        {
            var loanPayment = await _context.LoanPayments.FindAsync(id);
            if (loanPayment != null)
            {
                _context.LoanPayments.Remove(loanPayment);
                await _context.SaveChangesAsync();
            }
        }
    }
}
