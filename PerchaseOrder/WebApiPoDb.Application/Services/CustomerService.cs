using WebApiPoDb.Application.Contracts;
using WebApiPoDb.Models.Entities;
using WebApiPoDb.Repository;

namespace WebApiPoDb.Application.Services;

public class CustomerService(ICustomerRepository customerRepository) : ICustomerService
{
    public Task<IReadOnlyList<Customer>> GetAllCustomersAsync()
    {
        return customerRepository.GetAllCustomersAsync();
    }

    public Task<Customer?> GetCustomerByIdAsync(int id)
    {
        return customerRepository.GetCustomerByIdAsync(id);
    }

    public Task<IReadOnlyList<Customer>> GetCustomersByCityAsync(string city)
    {
        return customerRepository.GetCustomersByCityAsync(city);
    }
}
