using DAL;
using Entities;
using Microsoft.EntityFrameworkCore;
using Po.Repository.Interfaces;

namespace Po.Repository.Implementations;

public sealed class SupplierRepository(PoDbContext context) : Repository<Supplier>(context), ISupplierRepository
{
    protected override IQueryable<Supplier> Query => Set.Include(supplier => supplier.Products);

    protected override Task<bool> HasDependentsAsync(int id) =>
        Context.Products.AnyAsync(product => product.SupplierId == id);
}
