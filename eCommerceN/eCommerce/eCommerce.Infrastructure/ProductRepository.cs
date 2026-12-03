using eCommerce.Application.Contracts;
using eCommerce.Dal;
using eCommerce.Domain.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Infrastructure;

public class ProductRepository : IProductRepository
{
    private readonly ECommerceDbContext _dbContext;

    public ProductRepository(ECommerceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ProductSearchVm> GetProductsAsync(ProductSearchVm searchVm)
    {
        searchVm.PageNumber = Math.Max(1, searchVm.PageNumber);
        searchVm.PageSize = Math.Clamp(searchVm.PageSize, 1, 100);

        var query = _dbContext.Products.AsQueryable();

        // Search by product name
        if (!string.IsNullOrEmpty(searchVm.SearchTerm))
        {
            query = query.Where(p =>
                p.ProductName.Contains(searchVm.SearchTerm));
        }

        // Filter by shoe type
        if (!string.IsNullOrEmpty(searchVm.ShoeType))
        {
            query = query.Where(p =>
                p.ShoeType == searchVm.ShoeType);
        }

        // Filter by gender without being sensitive to casing or surrounding spaces.
        var gender = searchVm.Gender?.Trim();
        if (!string.IsNullOrEmpty(gender))
        {
            var normalizedGender = gender.ToLower();
            query = query.Where(p =>
                p.Gender != null && p.Gender.Trim().ToLower() == normalizedGender);
        }

        // Minimum price
        if (searchVm.MinPrice.HasValue)
        {
            query = query.Where(p =>
                p.UnitPrice >= searchVm.MinPrice.Value);
        }

        // Maximum price
        if (searchVm.MaxPrice.HasValue)
        {
            query = query.Where(p =>
                p.UnitPrice <= searchVm.MaxPrice.Value);
        }

        // Total matching records
        searchVm.TotalRecords = await query.CountAsync();

        // Calculate total pages and keep the requested page within the available range.
        searchVm.TotalPages = (int)Math.Ceiling(
            (double)searchVm.TotalRecords / searchVm.PageSize);
        searchVm.PageNumber = Math.Min(
            searchVm.PageNumber,
            Math.Max(searchVm.TotalPages, 1));

        // Pagination
        searchVm.Products = await query
            .OrderBy(p => p.ProductId)
            .Skip((searchVm.PageNumber - 1) * searchVm.PageSize)
            .Take(searchVm.PageSize)
            .ToListAsync();

        return searchVm;
    }
}