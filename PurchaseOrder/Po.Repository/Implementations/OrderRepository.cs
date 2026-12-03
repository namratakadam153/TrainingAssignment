using DAL;
using Entities;
using Microsoft.EntityFrameworkCore;
using Po.Repository.Interfaces;

namespace Po.Repository.Implementations;

public sealed class OrderRepository(PoDbContext context) : Repository<Order>(context), IOrderRepository
{
    protected override IQueryable<Order> Query => Set
        .Include(order => order.Customer)
        .Include(order => order.Employee)
        .Include(order => order.Shipper)
        .Include(order => order.Invoice)
        .Include(order => order.OrderDetails);

    protected override async Task<bool> HasDependentsAsync(int id) =>
        await Context.OrderDetails.AnyAsync(details => details.OrderId == id)
        || await Context.Invoices.AnyAsync(invoice => invoice.OrderId == id);
}
