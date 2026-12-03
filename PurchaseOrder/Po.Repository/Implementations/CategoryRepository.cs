using DAL;
using Entities;
using Microsoft.EntityFrameworkCore;
using Po.Repository.Interfaces;

namespace Po.Repository.Implementations;

public sealed class CategoryRepository(PoDbContext context) : ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> GetAllAsync() =>
        await context.Categories
            .AsNoTracking()
            .Include(category => category.Products)
            .OrderBy(category => category.CategoryName)
            .ToListAsync();

    public Task<Category?> GetByIdAsync(int id) =>
        context.Categories
            .AsNoTracking()
            .Include(category => category.Products)
            .SingleOrDefaultAsync(category => category.CategoryId == id);

    public async Task AddAsync(Category category)
    {
        var newCategory = new Category
        {
            CategoryName = category.CategoryName,
            Description = category.Description
        };
        await context.Categories.AddAsync(newCategory);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        var existingCategory = await context.Categories
            .SingleOrDefaultAsync(item => item.CategoryId == category.CategoryId);

        if (existingCategory is null)
        {
            throw new KeyNotFoundException($"Category {category.CategoryId} was not found.");
        }

        existingCategory.CategoryName = category.CategoryName;
        existingCategory.Description = category.Description;
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var category = await context.Categories.SingleOrDefaultAsync(item => item.CategoryId == id);

        if (category is null)
        {
            throw new KeyNotFoundException($"Category {id} was not found.");
        }

        if (await context.Products.AnyAsync(product => product.CategoryId == id))
        {
            throw new InvalidOperationException("This category cannot be deleted because it has products.");
        }

        context.Categories.Remove(category);
        await context.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
