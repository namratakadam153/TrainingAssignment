
using Banking.DAL;
using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Banking.Repository.Implementations
{
    public class BranchRepository : IBranchRepository
    {
        private readonly BankingDbContext _context;

        public BranchRepository(BankingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Branch>> GetAllBranchesAsync()
        {
            return await _context.Branches.ToListAsync();
        }

        public async Task<Branch?> GetBranchByIdAsync(int id)
        {
            return await _context.Branches
                .FirstOrDefaultAsync(b => b.BranchId == id);
        }

        public async Task AddBranchAsync(Branch branch)
        {
            await _context.Branches.AddAsync(branch);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBranchAsync(Branch branch)
        {
            _context.Branches.Update(branch);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBranchAsync(int id)
        {
            var branch = await _context.Branches.FindAsync(id);

            if (branch != null)
            {
                _context.Branches.Remove(branch);
                await _context.SaveChangesAsync();
            }
        }
    }
}
