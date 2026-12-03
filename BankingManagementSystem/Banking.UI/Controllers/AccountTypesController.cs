using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Banking.UI.Controllers
{
    public class AccountTypesController : Controller
    {
        private readonly IAccountTypeRepository _accountTypeRepository;
        private readonly ILogger<AccountTypesController> _logger;

        public AccountTypesController(
            IAccountTypeRepository accountTypeRepository,
            ILogger<AccountTypesController> logger)
        {
            _accountTypeRepository = accountTypeRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _accountTypeRepository.GetAllAccountTypesAsync());
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AccountType accountType)
        {
            if (!ModelState.IsValid)
                return View(accountType);

            try
            {
                await _accountTypeRepository.AddAccountTypeAsync(accountType);
                TempData["SuccessMessage"] = "Account type added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding account type.");
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                return View(accountType);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var accountType = await _accountTypeRepository.GetAccountTypeByIdAsync(id);
            return accountType == null ? NotFound() : View(accountType);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AccountType accountType)
        {
            if (id != accountType.AccountTypeId)
                return BadRequest();
            if (!ModelState.IsValid)
                return View(accountType);

            try
            {
                var existing = await _accountTypeRepository.GetAccountTypeByIdAsync(id);
                if (existing == null)
                    return NotFound();

                existing.TypeName = accountType.TypeName;
                existing.Description = accountType.Description;
                existing.MinimumBalance = accountType.MinimumBalance;
                existing.InterestRate = accountType.InterestRate;
                existing.IsActive = accountType.IsActive;
                await _accountTypeRepository.UpdateAccountTypeAsync(existing);
                TempData["SuccessMessage"] = "Account type updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating account type {AccountTypeId}.", id);
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                return View(accountType);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var accountType = await _accountTypeRepository.GetAccountTypeByIdAsync(id);
            return accountType == null ? NotFound() : View(accountType);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var accountType = await _accountTypeRepository.GetAccountTypeByIdAsync(id);
            return accountType == null ? NotFound() : View(accountType);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var accountType = await _accountTypeRepository.GetAccountTypeByIdAsync(id);
                if (accountType == null)
                    return NotFound();
                if (accountType.Accounts.Count > 0)
                {
                    TempData["ErrorMessage"] = "This account type cannot be deleted because accounts are using it. Deactivate it instead.";
                    return RedirectToAction(nameof(Index));
                }

                await _accountTypeRepository.DeleteAccountTypeAsync(id);
                TempData["SuccessMessage"] = "Account type deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting account type {AccountTypeId}.", id);
                TempData["ErrorMessage"] = "Unable to delete account type. " + ex.GetBaseException().Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
