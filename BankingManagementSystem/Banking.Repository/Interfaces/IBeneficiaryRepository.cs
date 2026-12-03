using Banking.Models;

namespace Banking.Repository.Interfaces
{
    public interface IBeneficiaryRepository
    {
        Task<IEnumerable<Beneficiary>> GetAllBeneficiariesAsync();
        Task<Beneficiary?> GetBeneficiaryByIdAsync(int id);
        Task AddBeneficiaryAsync(Beneficiary beneficiary);
        Task UpdateBeneficiaryAsync(Beneficiary beneficiary);
        Task DeleteBeneficiaryAsync(int id);
    }
}
