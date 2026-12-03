using DAL;
using Entities;
using Microsoft.EntityFrameworkCore;
using Po.Repository.Interfaces;

namespace Po.Repository.Implementations;

public sealed class EmployeeRepository(PoDbContext context) : Repository<Employee>(context), IEmployeeRepository
{
    protected override IQueryable<Employee> Query => Set.Include(employee => employee.Orders);

    protected override Task<bool> HasDependentsAsync(int id) =>
        Context.Orders.AnyAsync(order => order.EmployeeId == id);
}
