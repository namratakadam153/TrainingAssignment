
using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Banking.UI.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ILogger<CustomersController> _logger;

        public CustomersController(
            ICustomerRepository customerRepository,
            ILogger<CustomersController> logger)
        {
            _customerRepository = customerRepository;
            _logger = logger;
        }

        // GET: Customers
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var customers = await _customerRepository.GetAllCustomersAsync();

            return View(customers);
        }

        // GET: Customers/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (!ModelState.IsValid)
                return View(customer);

            try
            {
                customer.CreatedDate = DateTime.Now;

                await _customerRepository.AddCustomerAsync(customer);

                TempData["SuccessMessage"] = "Customer added successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding customer.");

                ModelState.AddModelError(
                    string.Empty,
                    ex.GetBaseException().Message);

                return View(customer);
            }
        }

        // GET: Customers/Edit/1
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }

        // POST: Customers/Edit/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            if (id != customer.CustomerId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(customer);

            try
            {
                var existingCustomer =
                    await _customerRepository.GetCustomerByIdAsync(id);

                if (existingCustomer == null)
                    return NotFound();

                existingCustomer.FirstName = customer.FirstName;
                existingCustomer.LastName = customer.LastName;
                existingCustomer.Email = customer.Email;
                existingCustomer.PhoneNumber = customer.PhoneNumber;
                existingCustomer.DateOfBirth = customer.DateOfBirth;
                existingCustomer.IsActive = customer.IsActive;

                await _customerRepository.UpdateCustomerAsync(existingCustomer);

                TempData["SuccessMessage"] = "Customer updated successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating customer.");

                ModelState.AddModelError(
                    string.Empty,
                    ex.GetBaseException().Message);

                return View(customer);
            }
        }

        // GET: Customers/Details/1
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }

        // GET: Customers/Delete/1
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }

        // POST: Customers/Delete/1
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var customer = await _customerRepository.GetCustomerByIdAsync(id);

                if (customer == null)
                    return NotFound();

                await _customerRepository.DeleteCustomerAsync(id);

                TempData["SuccessMessage"] = "Customer deleted successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting customer.");

                TempData["ErrorMessage"] =
                    "Unable to delete customer. " +
                    ex.GetBaseException().Message;

                return RedirectToAction(nameof(Index));
            }
        }
    }
}
