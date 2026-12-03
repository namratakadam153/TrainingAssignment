using Banking.DAL;
using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Banking.Repository.Implementations
{
    public class AccountTypeRepository : IAccountTypeRepository
    {
        private readonly BankingDbContext _context;

        public AccountTypeRepository(BankingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AccountType>> GetAllAccountTypesAsync()
        {
            return await _context.AccountTypes
                .Include(accountType => accountType.Accounts)
                .ToListAsync();
        }

        public async Task<AccountType?> GetAccountTypeByIdAsync(int id)
        {
            return await _context.AccountTypes
                .Include(accountType => accountType.Accounts)
                .FirstOrDefaultAsync(accountType => accountType.AccountTypeId == id);
        }

        public async Task AddAccountTypeAsync(AccountType accountType)
        {
            await _context.AccountTypes.AddAsync(accountType);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAccountTypeAsync(AccountType accountType)
        {
            _context.AccountTypes.Update(accountType);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAccountTypeAsync(int id)
        {
            var accountType = await _context.AccountTypes.FindAsync(id);
            if (accountType != null)
            {
                _context.AccountTypes.Remove(accountType);
                await _context.SaveChangesAsync();
            }
        }
    }
}
