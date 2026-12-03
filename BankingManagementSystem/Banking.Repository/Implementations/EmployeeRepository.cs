
using Banking.DAL;
using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Banking.Repository.Implementations
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly BankingDbContext _context;

        public EmployeeRepository(BankingDbContext context)
        {
            _context = context;
        }

        // Get All Employees
        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            return await _context.Employees
                .Include(e => e.Branch)
                .ToListAsync();
        }

        // Get Employee By ID
        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.Branch)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);
        }

        // Add Employee
        public async Task AddEmployeeAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        // Update Employee
        public async Task UpdateEmployeeAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }

        // Delete Employee
        public async Task DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
            }
        }
    }
}
