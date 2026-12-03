using Banking.Models;

namespace Banking.Repository.Interfaces
{
    public interface IDebitCardRepository
    {
        Task<IEnumerable<DebitCard>> GetAllDebitCardsAsync();
        Task<DebitCard?> GetDebitCardByIdAsync(int id);
        Task AddDebitCardAsync(DebitCard debitCard);
        Task UpdateDebitCardAsync(DebitCard debitCard);
        Task DeleteDebitCardAsync(int id);
    }
}
