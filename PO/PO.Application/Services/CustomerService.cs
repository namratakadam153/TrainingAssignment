
using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services
{
    public class CustomerService : ICustomerRepository
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _repository.GetAllCustomersAsync();
        }

        public async Task<Customer> GetCustomerByIdAsync(int id)
        {
            return await _repository.GetCustomerByIdAsync(id);
        }

        public async Task<IEnumerable<Customer>> GetCustomersByCityAsync(string city)
        {
            return await _repository.GetCustomersByCityAsync(city);
        }

        public async Task AddCustomerAsync(Customer customer)
        {
            await _repository.AddCustomerAsync(customer);
        }

        public async Task UpdateCustomerAsync(int id, Customer customer)
        {
            await _repository.UpdateCustomerAsync(id, customer);
        }

        public async Task DeleteCustomerAsync(int id)
        {
            await _repository.DeleteCustomerAsync(id);
        }
    }
}
