using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Banking.UI.Controllers
{
    public class DebitCardsController : Controller
    {
        private readonly IDebitCardRepository _debitCardRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly ILogger<DebitCardsController> _logger;

        public DebitCardsController(IDebitCardRepository debitCardRepository, IAccountRepository accountRepository, ILogger<DebitCardsController> logger)
        {
            _debitCardRepository = debitCardRepository;
            _accountRepository = accountRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index() => View(await _debitCardRepository.GetAllDebitCardsAsync());

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadAccountsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DebitCard debitCard)
        {
            await ValidateCardAsync(debitCard);
            if (!ModelState.IsValid)
            {
                await LoadAccountsAsync(debitCard.AccountId);
                return View(debitCard);
            }
            try
            {
                await _debitCardRepository.AddDebitCardAsync(debitCard);
                TempData["SuccessMessage"] = "Debit card added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding debit card.");
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                await LoadAccountsAsync(debitCard.AccountId);
                return View(debitCard);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var debitCard = await _debitCardRepository.GetDebitCardByIdAsync(id);
            if (debitCard == null)
                return NotFound();
            await LoadAccountsAsync(debitCard.AccountId);
            return View(debitCard);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DebitCard debitCard)
        {
            if (id != debitCard.DebitCardId)
                return BadRequest();
            await ValidateCardAsync(debitCard);
            if (!ModelState.IsValid)
            {
                await LoadAccountsAsync(debitCard.AccountId);
                return View(debitCard);
            }
            try
            {
                var existing = await _debitCardRepository.GetDebitCardByIdAsync(id);
                if (existing == null)
                    return NotFound();
                existing.AccountId = debitCard.AccountId;
                existing.CardNumber = debitCard.CardNumber;
                existing.CardHolderName = debitCard.CardHolderName;
                existing.IssueDate = debitCard.IssueDate;
                existing.ExpiryDate = debitCard.ExpiryDate;
                existing.CardStatus = debitCard.CardStatus;
                existing.IsActive = debitCard.IsActive;
                await _debitCardRepository.UpdateDebitCardAsync(existing);
                TempData["SuccessMessage"] = "Debit card updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating debit card {DebitCardId}.", id);
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                await LoadAccountsAsync(debitCard.AccountId);
                return View(debitCard);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var debitCard = await _debitCardRepository.GetDebitCardByIdAsync(id);
            return debitCard == null ? NotFound() : View(debitCard);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var debitCard = await _debitCardRepository.GetDebitCardByIdAsync(id);
            return debitCard == null ? NotFound() : View(debitCard);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var debitCard = await _debitCardRepository.GetDebitCardByIdAsync(id);
                if (debitCard == null)
                    return NotFound();
                debitCard.IsActive = false;
                debitCard.CardStatus = "Deactivated";
                await _debitCardRepository.UpdateDebitCardAsync(debitCard);
                TempData["SuccessMessage"] = "Debit card deactivated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating debit card {DebitCardId}.", id);
                TempData["ErrorMessage"] = "Unable to deactivate debit card. " + ex.GetBaseException().Message;
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task ValidateCardAsync(DebitCard debitCard)
        {
            if (!(await _accountRepository.GetAllAccountsAsync()).Any(account => account.AccountId == debitCard.AccountId && account.IsActive))
                ModelState.AddModelError(nameof(DebitCard.AccountId), "Select an active account.");
            if (debitCard.ExpiryDate <= debitCard.IssueDate)
                ModelState.AddModelError(nameof(DebitCard.ExpiryDate), "Expiry date must be after the issue date.");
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
