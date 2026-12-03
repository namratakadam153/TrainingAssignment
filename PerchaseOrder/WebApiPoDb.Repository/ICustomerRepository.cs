using WebApiPoDb.Models.Entities;

namespace WebApiPoDb.Repository;

public interface ICustomerRepository
{
    Task<IReadOnlyList<Customer>> GetAllCustomersAsync();
    Task<Customer?> GetCustomerByIdAsync(int id);
    Task<IReadOnlyList<Customer>> GetCustomersByCityAsync(string city);
}
