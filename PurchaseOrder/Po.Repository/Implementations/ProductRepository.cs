using DAL;
using Entities;
using Microsoft.EntityFrameworkCore;
using Po.Repository.Interfaces;

namespace Po.Repository.Implementations;

public sealed class ProductRepository(PoDbContext context) : Repository<Product>(context), IProductRepository
{
    protected override IQueryable<Product> Query => Set
        .Include(product => product.Category)
        .Include(product => product.Supplier);

    protected override Task<bool> HasDependentsAsync(int id) =>
        Context.OrderDetails.AnyAsync(details => details.ProductId == id);
}
