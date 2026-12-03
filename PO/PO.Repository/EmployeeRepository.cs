using Microsoft.EntityFrameworkCore;
using PO.Application.Contracts;
using PO.DAL;
using PO.Models;

namespace PO.Repository.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly PODbContext _context;

        public EmployeeRepository(PODbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            return await _context.Employees
                .Include(e => e.Manager)
                .Include(e => e.Subordinates)
                .ToListAsync();
        }

        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.Manager)
                .Include(e => e.Subordinates)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);
        }

        public async Task AddEmployeeAsync(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEmployeeAsync(int id, Employee employee)
        {
            employee.EmployeeId = id;
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }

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