using Banking.DAL;
using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Banking.Repository.Implementations
{
    public class DebitCardRepository : IDebitCardRepository
    {
        private readonly BankingDbContext _context;

        public DebitCardRepository(BankingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DebitCard>> GetAllDebitCardsAsync()
        {
            return await _context.DebitCards
                .Include(card => card.Account)
                    .ThenInclude(account => account.Customer)
                .ToListAsync();
        }

        public async Task<DebitCard?> GetDebitCardByIdAsync(int id)
        {
            return await _context.DebitCards
                .Include(card => card.Account)
                    .ThenInclude(account => account.Customer)
                .FirstOrDefaultAsync(card => card.DebitCardId == id);
        }

        public async Task AddDebitCardAsync(DebitCard debitCard)
        {
            await _context.DebitCards.AddAsync(debitCard);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateDebitCardAsync(DebitCard debitCard)
        {
            _context.DebitCards.Update(debitCard);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteDebitCardAsync(int id)
        {
            var debitCard = await _context.DebitCards.FindAsync(id);
            if (debitCard != null)
            {
                _context.DebitCards.Remove(debitCard);
                await _context.SaveChangesAsync();
            }
        }
    }
}
