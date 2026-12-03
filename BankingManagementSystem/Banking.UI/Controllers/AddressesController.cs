using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Banking.UI.Controllers
{
    public class AddressesController : Controller
    {
        private readonly IAddressRepository _addressRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ILogger<AddressesController> _logger;

        public AddressesController(IAddressRepository addressRepository, ICustomerRepository customerRepository, ILogger<AddressesController> logger)
        {
            _addressRepository = addressRepository;
            _customerRepository = customerRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index() => View(await _addressRepository.GetAllAddressesAsync());

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCustomersAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Address address)
        {
            await ValidateCustomerAsync(address.CustomerId);
            if (!ModelState.IsValid)
            {
                await LoadCustomersAsync(address.CustomerId);
                return View(address);
            }
            try
            {
                await _addressRepository.AddAddressAsync(address);
                TempData["SuccessMessage"] = "Address added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding address.");
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                await LoadCustomersAsync(address.CustomerId);
                return View(address);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var address = await _addressRepository.GetAddressByIdAsync(id);
            if (address == null)
                return NotFound();
            await LoadCustomersAsync(address.CustomerId);
            return View(address);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Address address)
        {
            if (id != address.AddressId)
                return BadRequest();
            await ValidateCustomerAsync(address.CustomerId);
            if (!ModelState.IsValid)
            {
                await LoadCustomersAsync(address.CustomerId);
                return View(address);
            }
            try
            {
                var existing = await _addressRepository.GetAddressByIdAsync(id);
                if (existing == null)
                    return NotFound();
                existing.CustomerId = address.CustomerId;
                existing.AddressLine = address.AddressLine;
                existing.City = address.City;
                existing.State = address.State;
                existing.Country = address.Country;
                existing.PostalCode = address.PostalCode;
                existing.AddressType = address.AddressType;
                existing.IsPrimary = address.IsPrimary;
                await _addressRepository.UpdateAddressAsync(existing);
                TempData["SuccessMessage"] = "Address updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating address {AddressId}.", id);
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                await LoadCustomersAsync(address.CustomerId);
                return View(address);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var address = await _addressRepository.GetAddressByIdAsync(id);
            return address == null ? NotFound() : View(address);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var address = await _addressRepository.GetAddressByIdAsync(id);
            return address == null ? NotFound() : View(address);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                if (await _addressRepository.GetAddressByIdAsync(id) == null)
                    return NotFound();
                await _addressRepository.DeleteAddressAsync(id);
                TempData["SuccessMessage"] = "Address deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting address {AddressId}.", id);
                TempData["ErrorMessage"] = "Unable to delete address. " + ex.GetBaseException().Message;
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task ValidateCustomerAsync(int customerId)
        {
            if (!(await _customerRepository.GetAllCustomersAsync()).Any(customer => customer.CustomerId == customerId && customer.IsActive))
                ModelState.AddModelError(nameof(Address.CustomerId), "Select an active customer.");
        }

        private async Task LoadCustomersAsync(int? selectedCustomerId = null)
        {
            ViewBag.Customers = new SelectList(
                (await _customerRepository.GetAllCustomersAsync()).Where(customer => customer.IsActive)
                    .Select(customer => new { customer.CustomerId, Name = customer.FirstName + " " + customer.LastName }),
                "CustomerId", "Name", selectedCustomerId);
        }
    }
}
