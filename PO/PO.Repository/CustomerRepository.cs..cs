
using Microsoft.EntityFrameworkCore;
using PO.DAL;
using PO.Models;
using PO.Application.Contracts;

namespace PO.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly PODbContext _context;

        public CustomerRepository(PODbContext context)
        {
            _context = context;
        }

        // Get All Customers
        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers.ToListAsync();
        }

        // Get Customer By ID
        public async Task<Customer> GetCustomerByIdAsync(int id)
        {
            return (await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == id))!;
        }

        // Get Customers By City
        public async Task<IEnumerable<Customer>> GetCustomersByCityAsync(string city)
        {
            return await _context.Customers
                .Where(c => c.City == city)
                .ToListAsync();
        }

        // Add Customer
        public async Task AddCustomerAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
        }

        // Update Customer
        public async Task UpdateCustomerAsync(int id, Customer customer)
        {
            customer.CustomerId = id;

            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
        }

        // Delete Customer
        public async Task DeleteCustomerAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
        }
    }
}
