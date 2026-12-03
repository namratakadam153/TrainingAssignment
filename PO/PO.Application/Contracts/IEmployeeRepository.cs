using PO.Models;

namespace PO.Application.Contracts
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();

        Task<Employee> GetEmployeeByIdAsync(int id);

        Task AddEmployeeAsync(Employee employee);

        Task UpdateEmployeeAsync(int id, Employee employee);

        Task DeleteEmployeeAsync(int id);
    }
}