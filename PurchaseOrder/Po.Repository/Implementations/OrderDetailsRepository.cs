using DAL;
using Entities;
using Microsoft.EntityFrameworkCore;
using Po.Repository.Interfaces;

namespace Po.Repository.Implementations;

public sealed class OrderDetailsRepository(PoDbContext context) : Repository<OrderDetails>(context), IOrderDetailsRepository
{
    protected override IQueryable<OrderDetails> Query => Set
        .Include(details => details.Order)
        .Include(details => details.Product);
}
