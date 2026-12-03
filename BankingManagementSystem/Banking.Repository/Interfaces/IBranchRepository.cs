
using Banking.Models;

namespace Banking.Repository.Interfaces
{
    public interface IBranchRepository
    {
        Task<IEnumerable<Branch>> GetAllBranchesAsync();

        Task<Branch?> GetBranchByIdAsync(int id);

        Task AddBranchAsync(Branch branch);

        Task UpdateBranchAsync(Branch branch);

        Task DeleteBranchAsync(int id);
    }
}
