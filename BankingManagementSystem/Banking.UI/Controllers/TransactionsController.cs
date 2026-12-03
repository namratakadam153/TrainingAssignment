using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Banking.UI.Controllers
{
    public class TransactionsController : Controller
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly ILogger<TransactionsController> _logger;

        public TransactionsController(
            ITransactionRepository transactionRepository,
            IAccountRepository accountRepository,
            ILogger<TransactionsController> logger)
        {
            _transactionRepository = transactionRepository;
            _accountRepository = accountRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index() => View(await _transactionRepository.GetAllTransactionsAsync());

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadAccountsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Transaction transaction)
        {
            await ValidateAccountAsync(transaction.AccountId);
            if (!ModelState.IsValid)
            {
                await LoadAccountsAsync(transaction.AccountId);
                return View(transaction);
            }
            try
            {
                await _transactionRepository.AddTransactionAsync(transaction);
                TempData["SuccessMessage"] = "Transaction added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding transaction.");
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                await LoadAccountsAsync(transaction.AccountId);
                return View(transaction);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var transaction = await _transactionRepository.GetTransactionByIdAsync(id);
            if (transaction == null)
                return NotFound();
            await LoadAccountsAsync(transaction.AccountId);
            return View(transaction);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Transaction transaction)
        {
            if (id != transaction.TransactionId)
                return BadRequest();
            await ValidateAccountAsync(transaction.AccountId);
            if (!ModelState.IsValid)
            {
                await LoadAccountsAsync(transaction.AccountId);
                return View(transaction);
            }
            try
            {
                var existing = await _transactionRepository.GetTransactionByIdAsync(id);
                if (existing == null)
                    return NotFound();
                existing.TransactionReference = transaction.TransactionReference;
                existing.AccountId = transaction.AccountId;
                existing.TransactionType = transaction.TransactionType;
                existing.Amount = transaction.Amount;
                existing.TransactionDate = transaction.TransactionDate;
                existing.Description = transaction.Description;
                existing.Status = transaction.Status;
                await _transactionRepository.UpdateTransactionAsync(existing);
                TempData["SuccessMessage"] = "Transaction updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating transaction {TransactionId}.", id);
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                await LoadAccountsAsync(transaction.AccountId);
                return View(transaction);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var transaction = await _transactionRepository.GetTransactionByIdAsync(id);
            return transaction == null ? NotFound() : View(transaction);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var transaction = await _transactionRepository.GetTransactionByIdAsync(id);
            return transaction == null ? NotFound() : View(transaction);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                if (await _transactionRepository.GetTransactionByIdAsync(id) == null)
                    return NotFound();
                await _transactionRepository.DeleteTransactionAsync(id);
                TempData["SuccessMessage"] = "Transaction deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting transaction {TransactionId}.", id);
                TempData["ErrorMessage"] = "Unable to delete transaction. " + ex.GetBaseException().Message;
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task ValidateAccountAsync(int accountId)
        {
            if (!(await _accountRepository.GetAllAccountsAsync()).Any(account => account.AccountId == accountId && account.IsActive))
                ModelState.AddModelError(nameof(Transaction.AccountId), "Select an active account.");
        }

        private async Task LoadAccountsAsync(int? selectedAccountId = null)
        {
            ViewBag.Accounts = new SelectList(
                (await _accountRepository.GetAllAccountsAsync()).Where(account => account.IsActive)
                    .Select(account => new { account.AccountId, Name = account.AccountNumber.Length > 4 ? new string('*', account.AccountNumber.Length - 4) + account.AccountNumber[^4..] : "****" }),
                "AccountId", "Name", selectedAccountId);
        }
    }
}
