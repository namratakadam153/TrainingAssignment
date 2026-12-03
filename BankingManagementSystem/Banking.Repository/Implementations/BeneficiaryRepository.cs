using Banking.DAL;
using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Banking.Repository.Implementations
{
    public class BeneficiaryRepository : IBeneficiaryRepository
    {
        private readonly BankingDbContext _context;

        public BeneficiaryRepository(BankingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Beneficiary>> GetAllBeneficiariesAsync()
        {
            return await _context.Beneficiaries.Include(beneficiary => beneficiary.Customer).ToListAsync();
        }

        public async Task<Beneficiary?> GetBeneficiaryByIdAsync(int id)
        {
            return await _context.Beneficiaries
                .Include(beneficiary => beneficiary.Customer)
                .FirstOrDefaultAsync(beneficiary => beneficiary.BeneficiaryId == id);
        }

        public async Task AddBeneficiaryAsync(Beneficiary beneficiary)
        {
            await _context.Beneficiaries.AddAsync(beneficiary);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBeneficiaryAsync(Beneficiary beneficiary)
        {
            _context.Beneficiaries.Update(beneficiary);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBeneficiaryAsync(int id)
        {
            var beneficiary = await _context.Beneficiaries.FindAsync(id);
            if (beneficiary != null)
            {
                _context.Beneficiaries.Remove(beneficiary);
                await _context.SaveChangesAsync();
            }
        }
    }
}
