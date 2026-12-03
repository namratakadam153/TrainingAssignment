using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Banking.UI.Controllers
{
    public class AccountsController : Controller
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IBranchRepository _branchRepository;
        private readonly IAccountTypeRepository _accountTypeRepository;
        private readonly ILogger<AccountsController> _logger;

        public AccountsController(
            IAccountRepository accountRepository,
            ICustomerRepository customerRepository,
            IBranchRepository branchRepository,
            IAccountTypeRepository accountTypeRepository,
            ILogger<AccountsController> logger)
        {
            _accountRepository = accountRepository;
            _customerRepository = customerRepository;
            _branchRepository = branchRepository;
            _accountTypeRepository = accountTypeRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index() => View(await _accountRepository.GetAllAccountsAsync());

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadSelectionsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Account account)
        {
            await ValidateSelectionsAsync(account);
            if (!ModelState.IsValid)
            {
                await LoadSelectionsAsync(account);
                return View(account);
            }

            try
            {
                await _accountRepository.AddAccountAsync(account);
                TempData["SuccessMessage"] = "Account added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding account.");
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                await LoadSelectionsAsync(account);
                return View(account);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var account = await _accountRepository.GetAccountByIdAsync(id);
            if (account == null)
                return NotFound();
            await LoadSelectionsAsync(account);
            return View(account);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Account account)
        {
            if (id != account.AccountId)
                return BadRequest();
            await ValidateSelectionsAsync(account);
            if (!ModelState.IsValid)
            {
                await LoadSelectionsAsync(account);
                return View(account);
            }

            try
            {
                var existing = await _accountRepository.GetAccountByIdAsync(id);
                if (existing == null)
                    return NotFound();

                existing.AccountNumber = account.AccountNumber;
                existing.CustomerId = account.CustomerId;
                existing.BranchId = account.BranchId;
                existing.AccountTypeId = account.AccountTypeId;
                existing.Balance = account.Balance;
                existing.OpeningDate = account.OpeningDate;
                existing.AccountStatus = account.AccountStatus;
                existing.IsActive = account.IsActive;
                await _accountRepository.UpdateAccountAsync(existing);
                TempData["SuccessMessage"] = "Account updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating account {AccountId}.", id);
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                await LoadSelectionsAsync(account);
                return View(account);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var account = await _accountRepository.GetAccountByIdAsync(id);
            return account == null ? NotFound() : View(account);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var account = await _accountRepository.GetAccountByIdAsync(id);
            return account == null ? NotFound() : View(account);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var account = await _accountRepository.GetAccountByIdAsync(id);
                if (account == null)
                    return NotFound();
                if (account.Transactions.Count > 0 || account.DebitCards.Count > 0)
                {
                    TempData["ErrorMessage"] = "This account cannot be deleted because it has transaction or debit card records. Deactivate it from Edit instead.";
                    return RedirectToAction(nameof(Index));
                }

                await _accountRepository.DeleteAccountAsync(id);
                TempData["SuccessMessage"] = "Account deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting account {AccountId}.", id);
                TempData["ErrorMessage"] = "Unable to delete account. " + ex.GetBaseException().Message;
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task ValidateSelectionsAsync(Account account)
        {
            if (!(await _customerRepository.GetAllCustomersAsync()).Any(customer => customer.CustomerId == account.CustomerId && customer.IsActive))
                ModelState.AddModelError(nameof(account.CustomerId), "Select an active customer.");
            if (!(await _branchRepository.GetAllBranchesAsync()).Any(branch => branch.BranchId == account.BranchId && branch.IsActive))
                ModelState.AddModelError(nameof(account.BranchId), "Select an active branch.");
            if (!(await _accountTypeRepository.GetAllAccountTypesAsync()).Any(type => type.AccountTypeId == account.AccountTypeId && type.IsActive))
                ModelState.AddModelError(nameof(account.AccountTypeId), "Select an active account type.");
        }

        private async Task LoadSelectionsAsync(Account? account = null)
        {
            ViewBag.Customers = new SelectList(
                (await _customerRepository.GetAllCustomersAsync()).Where(customer => customer.IsActive)
                    .Select(customer => new { customer.CustomerId, Name = customer.FirstName + " " + customer.LastName }),
                "CustomerId", "Name", account?.CustomerId);
            ViewBag.Branches = new SelectList(
                (await _branchRepository.GetAllBranchesAsync()).Where(branch => branch.IsActive),
                "BranchId", "BranchName", account?.BranchId);
            ViewBag.AccountTypes = new SelectList(
                (await _accountTypeRepository.GetAllAccountTypesAsync()).Where(type => type.IsActive),
                "AccountTypeId", "TypeName", account?.AccountTypeId);
        }
    }
}
