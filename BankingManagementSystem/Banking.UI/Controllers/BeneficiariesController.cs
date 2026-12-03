using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Banking.UI.Controllers
{
    public class BeneficiariesController : Controller
    {
        private readonly IBeneficiaryRepository _beneficiaryRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ILogger<BeneficiariesController> _logger;

        public BeneficiariesController(IBeneficiaryRepository beneficiaryRepository, ICustomerRepository customerRepository, ILogger<BeneficiariesController> logger)
        {
            _beneficiaryRepository = beneficiaryRepository;
            _customerRepository = customerRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index() => View(await _beneficiaryRepository.GetAllBeneficiariesAsync());

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCustomersAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Beneficiary beneficiary)
        {
            await ValidateCustomerAsync(beneficiary.CustomerId);
            if (!ModelState.IsValid)
            {
                await LoadCustomersAsync(beneficiary.CustomerId);
                return View(beneficiary);
            }
            try
            {
                await _beneficiaryRepository.AddBeneficiaryAsync(beneficiary);
                TempData["SuccessMessage"] = "Beneficiary added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding beneficiary.");
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                await LoadCustomersAsync(beneficiary.CustomerId);
                return View(beneficiary);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var beneficiary = await _beneficiaryRepository.GetBeneficiaryByIdAsync(id);
            if (beneficiary == null)
                return NotFound();
            await LoadCustomersAsync(beneficiary.CustomerId);
            return View(beneficiary);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Beneficiary beneficiary)
        {
            if (id != beneficiary.BeneficiaryId)
                return BadRequest();
            await ValidateCustomerAsync(beneficiary.CustomerId);
            if (!ModelState.IsValid)
            {
                await LoadCustomersAsync(beneficiary.CustomerId);
                return View(beneficiary);
            }
            try
            {
                var existing = await _beneficiaryRepository.GetBeneficiaryByIdAsync(id);
                if (existing == null)
                    return NotFound();
                existing.CustomerId = beneficiary.CustomerId;
                existing.BeneficiaryName = beneficiary.BeneficiaryName;
                existing.AccountNumber = beneficiary.AccountNumber;
                existing.IFSCCode = beneficiary.IFSCCode;
                existing.BankName = beneficiary.BankName;
                existing.AddedDate = beneficiary.AddedDate;
                existing.IsActive = beneficiary.IsActive;
                await _beneficiaryRepository.UpdateBeneficiaryAsync(existing);
                TempData["SuccessMessage"] = "Beneficiary updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating beneficiary {BeneficiaryId}.", id);
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                await LoadCustomersAsync(beneficiary.CustomerId);
                return View(beneficiary);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var beneficiary = await _beneficiaryRepository.GetBeneficiaryByIdAsync(id);
            return beneficiary == null ? NotFound() : View(beneficiary);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var beneficiary = await _beneficiaryRepository.GetBeneficiaryByIdAsync(id);
            return beneficiary == null ? NotFound() : View(beneficiary);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var beneficiary = await _beneficiaryRepository.GetBeneficiaryByIdAsync(id);
                if (beneficiary == null)
                    return NotFound();
                beneficiary.IsActive = false;
                await _beneficiaryRepository.UpdateBeneficiaryAsync(beneficiary);
                TempData["SuccessMessage"] = "Beneficiary deactivated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating beneficiary {BeneficiaryId}.", id);
                TempData["ErrorMessage"] = "Unable to deactivate beneficiary. " + ex.GetBaseException().Message;
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task ValidateCustomerAsync(int customerId)
        {
            if (!(await _customerRepository.GetAllCustomersAsync()).Any(customer => customer.CustomerId == customerId && customer.IsActive))
                ModelState.AddModelError(nameof(Beneficiary.CustomerId), "Select an active customer.");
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
