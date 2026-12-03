using Microsoft.EntityFrameworkCore;
using WebApiPoDb.DAL.Context;
using WebApiPoDb.Models.Entities;

namespace WebApiPoDb.Repository;

public class CustomerRepository(ApplicationDbContext dbContext) : ICustomerRepository
{
    public async Task<IReadOnlyList<Customer>> GetAllCustomersAsync()
    {
        return await dbContext.Customers
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<Customer?> GetCustomerByIdAsync(int id)
    {
        return dbContext.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(customer => customer.CustomerId == id);
    }

    public async Task<IReadOnlyList<Customer>> GetCustomersByCityAsync(string city)
    {
        return await dbContext.Customers
            .AsNoTracking()
            .Where(customer => customer.City == city)
            .ToListAsync();
    }
}
