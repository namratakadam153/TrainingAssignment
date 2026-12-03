
using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Banking.UI.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IBranchRepository _branchRepository;
        private readonly ILogger<EmployeesController> _logger;

        public EmployeesController(
            IEmployeeRepository employeeRepository,
            IBranchRepository branchRepository,
            ILogger<EmployeesController> logger)
        {
            _employeeRepository = employeeRepository;
            _branchRepository = branchRepository;
            _logger = logger;
        }

        // Load Branch Dropdown
        private async Task LoadBranchesAsync()
        {
            var branches = await _branchRepository.GetAllBranchesAsync();

            ViewBag.Branches = new SelectList(
                branches.Where(b => b.IsActive),
                "BranchId",
                "BranchName"
            );
        }

        // 1. Display All Employees
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var employees = await _employeeRepository.GetAllEmployeesAsync();
            return View(employees);
        }

        // 2. Display Create Form
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadBranchesAsync();
            return View();
        }

        // 2. Insert Employee
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                await LoadBranchesAsync();
                return View(employee);
            }

            try
            {
                await _employeeRepository.AddEmployeeAsync(employee);

                TempData["SuccessMessage"] = "Employee added successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding employee.");

                ModelState.AddModelError(
                    string.Empty,
                    ex.GetBaseException().Message);

                await LoadBranchesAsync();
                return View(employee);
            }
        }

        // 3. Display Edit Form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(id);

            if (employee == null)
                return NotFound();

            await LoadBranchesAsync();
            return View(employee);
        }

        // 3. Update Employee
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee)
        {
            if (id != employee.EmployeeId)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await LoadBranchesAsync();
                return View(employee);
            }

            try
            {
                var existingEmployee =
                    await _employeeRepository.GetEmployeeByIdAsync(id);

                if (existingEmployee == null)
                    return NotFound();

                existingEmployee.FirstName = employee.FirstName;
                existingEmployee.LastName = employee.LastName;
                existingEmployee.Email = employee.Email;
                existingEmployee.PhoneNumber = employee.PhoneNumber;
                existingEmployee.Designation = employee.Designation;
                existingEmployee.JoiningDate = employee.JoiningDate;
                existingEmployee.Salary = employee.Salary;
                existingEmployee.BranchId = employee.BranchId;
                existingEmployee.IsActive = employee.IsActive;

                await _employeeRepository.UpdateEmployeeAsync(existingEmployee);

                TempData["SuccessMessage"] = "Employee updated successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating employee.");

                ModelState.AddModelError(
                    string.Empty,
                    ex.GetBaseException().Message);

                await LoadBranchesAsync();
                return View(employee);
            }
        }

        // 4. Display Employee Details
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }

        // 5. Display Delete Confirmation
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }

        // 5. Delete Employee
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var employee = await _employeeRepository.GetEmployeeByIdAsync(id);

                if (employee == null)
                    return NotFound();

                await _employeeRepository.DeleteEmployeeAsync(id);

                TempData["SuccessMessage"] = "Employee deleted successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employee.");

                TempData["ErrorMessage"] =
                    "Unable to delete employee. " +
                    ex.GetBaseException().Message;

                return RedirectToAction(nameof(Index));
            }
        }
    }
}
