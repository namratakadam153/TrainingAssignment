using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Banking.UI.Controllers
{
    public class LoansController : Controller
    {
        private readonly ILoanRepository _loanRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ILogger<LoansController> _logger;

        public LoansController(ILoanRepository loanRepository, ICustomerRepository customerRepository, ILogger<LoansController> logger)
        {
            _loanRepository = loanRepository;
            _customerRepository = customerRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index() => View(await _loanRepository.GetAllLoansAsync());

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCustomersAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Loan loan)
        {
            await ValidateLoanAsync(loan);
            if (!ModelState.IsValid)
            {
                await LoadCustomersAsync(loan.CustomerId);
                return View(loan);
            }
            try
            {
                await _loanRepository.AddLoanAsync(loan);
                TempData["SuccessMessage"] = "Loan added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding loan.");
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                await LoadCustomersAsync(loan.CustomerId);
                return View(loan);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var loan = await _loanRepository.GetLoanByIdAsync(id);
            if (loan == null)
                return NotFound();
            await LoadCustomersAsync(loan.CustomerId);
            return View(loan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Loan loan)
        {
            if (id != loan.LoanId)
                return BadRequest();
            await ValidateLoanAsync(loan);
            if (!ModelState.IsValid)
            {
                await LoadCustomersAsync(loan.CustomerId);
                return View(loan);
            }
            try
            {
                var existing = await _loanRepository.GetLoanByIdAsync(id);
                if (existing == null)
                    return NotFound();
                existing.CustomerId = loan.CustomerId;
                existing.LoanType = loan.LoanType;
                existing.LoanAmount = loan.LoanAmount;
                existing.InterestRate = loan.InterestRate;
                existing.LoanTenureMonths = loan.LoanTenureMonths;
                existing.ApplicationDate = loan.ApplicationDate;
                existing.ApprovalDate = loan.ApprovalDate;
                existing.LoanStatus = loan.LoanStatus;
                await _loanRepository.UpdateLoanAsync(existing);
                TempData["SuccessMessage"] = "Loan updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating loan {LoanId}.", id);
                ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                await LoadCustomersAsync(loan.CustomerId);
                return View(loan);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var loan = await _loanRepository.GetLoanByIdAsync(id);
            return loan == null ? NotFound() : View(loan);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var loan = await _loanRepository.GetLoanByIdAsync(id);
            return loan == null ? NotFound() : View(loan);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var loan = await _loanRepository.GetLoanByIdAsync(id);
                if (loan == null)
                    return NotFound();
                if (loan.LoanPayments.Count > 0)
                {
                    TempData["ErrorMessage"] = "This loan cannot be deleted because it has payment records. Update its status instead.";
                    return RedirectToAction(nameof(Index));
                }
                await _loanRepository.DeleteLoanAsync(id);
                TempData["SuccessMessage"] = "Loan deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting loan {LoanId}.", id);
                TempData["ErrorMessage"] = "Unable to delete loan. " + ex.GetBaseException().Message;
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task ValidateLoanAsync(Loan loan)
        {
            if (!(await _customerRepository.GetAllCustomersAsync()).Any(customer => customer.CustomerId == loan.CustomerId && customer.IsActive))
                ModelState.AddModelError(nameof(Loan.CustomerId), "Select an active customer.");
            if (loan.LoanAmount <= 0)
                ModelState.AddModelError(nameof(Loan.LoanAmount), "Loan amount must be greater than zero.");
            if (loan.InterestRate < 0)
                ModelState.AddModelError(nameof(Loan.InterestRate), "Interest rate cannot be negative.");
            if (loan.LoanTenureMonths <= 0)
                ModelState.AddModelError(nameof(Loan.LoanTenureMonths), "Loan tenure must be greater than zero.");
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
