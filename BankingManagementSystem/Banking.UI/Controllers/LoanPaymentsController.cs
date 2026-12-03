using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Banking.UI.Controllers
{
    public class LoanPaymentsController : Controller
    {
        private readonly ILoanPaymentRepository _loanPaymentRepository;
        private readonly ILoanRepository _loanRepository;
        private readonly ILogger<LoanPaymentsController> _logger;

        public LoanPaymentsController(ILoanPaymentRepository loanPaymentRepository, ILoanRepository loanRepository, ILogger<LoanPaymentsController> logger)
        {
            _loanPaymentRepository = loanPaymentRepository;
            _loanRepository = loanRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index() => View(await _loanPaymentRepository.GetAllLoanPaymentsAsync());

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadLoansAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LoanPayment loanPayment)
        {
            await ValidatePaymentAsync(loanPayment);
            if (!ModelState.IsValid)
            {
                await LoadLoansAsync(loanPayment.LoanId);
                return View(loanPayment);
            }
            try
            {
                await _loanPaymentRepository.AddLoanPaymentAsync(loanPayment);
                TempData["SuccessMessage"] = "Loan payment added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding loan payment.");
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                await LoadLoansAsync(loanPayment.LoanId);
                return View(loanPayment);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var payment = await _loanPaymentRepository.GetLoanPaymentByIdAsync(id);
            if (payment == null)
                return NotFound();
            await LoadLoansAsync(payment.LoanId);
            return View(payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LoanPayment loanPayment)
        {
            if (id != loanPayment.LoanPaymentId)
                return BadRequest();
            await ValidatePaymentAsync(loanPayment);
            if (!ModelState.IsValid)
            {
                await LoadLoansAsync(loanPayment.LoanId);
                return View(loanPayment);
            }
            try
            {
                var existing = await _loanPaymentRepository.GetLoanPaymentByIdAsync(id);
                if (existing == null)
                    return NotFound();
                existing.LoanId = loanPayment.LoanId;
                existing.PaymentAmount = loanPayment.PaymentAmount;
                existing.PrincipalAmount = loanPayment.PrincipalAmount;
                existing.InterestAmount = loanPayment.InterestAmount;
                existing.PaymentDate = loanPayment.PaymentDate;
                existing.DueDate = loanPayment.DueDate;
                existing.PaymentStatus = loanPayment.PaymentStatus;
                await _loanPaymentRepository.UpdateLoanPaymentAsync(existing);
                TempData["SuccessMessage"] = "Loan payment updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating loan payment {LoanPaymentId}.", id);
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                await LoadLoansAsync(loanPayment.LoanId);
                return View(loanPayment);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var payment = await _loanPaymentRepository.GetLoanPaymentByIdAsync(id);
            return payment == null ? NotFound() : View(payment);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var payment = await _loanPaymentRepository.GetLoanPaymentByIdAsync(id);
            return payment == null ? NotFound() : View(payment);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                if (await _loanPaymentRepository.GetLoanPaymentByIdAsync(id) == null)
                    return NotFound();
                await _loanPaymentRepository.DeleteLoanPaymentAsync(id);
                TempData["SuccessMessage"] = "Loan payment deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting loan payment {LoanPaymentId}.", id);
                TempData["ErrorMessage"] = "Unable to delete loan payment. " + ex.GetBaseException().Message;
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task ValidatePaymentAsync(LoanPayment payment)
        {
            if (!(await _loanRepository.GetAllLoansAsync()).Any(loan => loan.LoanId == payment.LoanId))
                ModelState.AddModelError(nameof(LoanPayment.LoanId), "Select an existing loan.");
            if (payment.PaymentAmount <= 0)
                ModelState.AddModelError(nameof(LoanPayment.PaymentAmount), "Payment amount must be greater than zero.");
            if (payment.PrincipalAmount < 0 || payment.InterestAmount < 0)
                ModelState.AddModelError(string.Empty, "Principal and interest amounts cannot be negative.");
        }

        private async Task LoadLoansAsync(int? selectedLoanId = null)
        {
            ViewBag.Loans = new SelectList(
                (await _loanRepository.GetAllLoansAsync()).Select(loan => new { loan.LoanId, Name = loan.Customer.FirstName + " " + loan.Customer.LastName + " - " + loan.LoanType }),
                "LoanId", "Name", selectedLoanId);
        }
    }
}
