using DAL;
using Entities;
using Microsoft.EntityFrameworkCore;
using Po.Repository.Interfaces;

namespace Po.Repository.Implementations;

public sealed class CustomerRepository(PoDbContext context) : Repository<Customer>(context), ICustomerRepository
{
    protected override IQueryable<Customer> Query => Set.Include(customer => customer.Orders);

    protected override Task<bool> HasDependentsAsync(int id) =>
        Context.Orders.AnyAsync(order => order.CustomerId == id);
}
