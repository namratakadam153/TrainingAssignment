using PO.Models;

namespace PO.Application.Contracts
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();

        Task<Category> GetCategoryByIdAsync(int id);

        Task AddCategoryAsync(Category category);

        Task UpdateCategoryAsync(int id, Category category);

        Task DeleteCategoryAsync(int id);
    }
}