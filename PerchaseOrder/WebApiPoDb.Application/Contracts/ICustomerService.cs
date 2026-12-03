using WebApiPoDb.Models.Entities;

namespace WebApiPoDb.Application.Contracts;

public interface ICustomerService
{
    Task<IReadOnlyList<Customer>> GetAllCustomersAsync();
    Task<Customer?> GetCustomerByIdAsync(int id);
    Task<IReadOnlyList<Customer>> GetCustomersByCityAsync(string city);
}
