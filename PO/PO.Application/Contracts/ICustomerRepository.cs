
using PO.Models;

namespace PO.Application.Contracts
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetAllCustomersAsync();

        Task<Customer> GetCustomerByIdAsync(int id);

        Task<IEnumerable<Customer>> GetCustomersByCityAsync(string city);

        Task AddCustomerAsync(Customer customer);

        Task UpdateCustomerAsync(int id, Customer customer);

        Task DeleteCustomerAsync(int id);
    }
}
