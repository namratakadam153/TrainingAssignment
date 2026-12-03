
using Banking.Models;
using Banking.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Banking.UI.Controllers
{
    public class BranchesController : Controller
    {
        private readonly IBranchRepository _branchRepository;
        private readonly ILogger<BranchesController> _logger;

        public BranchesController(
            IBranchRepository branchRepository,
            ILogger<BranchesController> logger)
        {
            _branchRepository = branchRepository;
            _logger = logger;
        }

        // 1. Display All Branches
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var branches = await _branchRepository.GetAllBranchesAsync();

            return View(branches);
        }

        // 2. Display Create Form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 2. Insert Branch
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Branch branch)
        {
            if (!ModelState.IsValid)
                return View(branch);

            try
            {
                branch.CreatedDate = DateTime.Now;

                await _branchRepository.AddBranchAsync(branch);

                TempData["SuccessMessage"] = "Branch added successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding branch.");

                ModelState.AddModelError(
                    string.Empty,
                    ex.GetBaseException().Message);

                return View(branch);
            }
        }

        // 3. Display Edit Form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var branch = await _branchRepository.GetBranchByIdAsync(id);

            if (branch == null)
                return NotFound();

            return View(branch);
        }

        // 3. Update Branch
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Branch branch)
        {
            if (id != branch.BranchId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(branch);

            try
            {
                var existingBranch =
                    await _branchRepository.GetBranchByIdAsync(id);

                if (existingBranch == null)
                    return NotFound();

                existingBranch.BranchName = branch.BranchName;
                existingBranch.IFSCCode = branch.IFSCCode;
                existingBranch.BranchAddress = branch.BranchAddress;
                existingBranch.City = branch.City;
                existingBranch.State = branch.State;
                existingBranch.ContactNumber = branch.ContactNumber;
                existingBranch.IsActive = branch.IsActive;

                await _branchRepository.UpdateBranchAsync(existingBranch);

                TempData["SuccessMessage"] = "Branch updated successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating branch.");

                ModelState.AddModelError(
                    string.Empty,
                    ex.GetBaseException().Message);

                return View(branch);
            }
        }

        // 4. Display Branch Details
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var branch = await _branchRepository.GetBranchByIdAsync(id);

            if (branch == null)
                return NotFound();

            return View(branch);
        }

        // 5. Display Delete Confirmation
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var branch = await _branchRepository.GetBranchByIdAsync(id);

            if (branch == null)
                return NotFound();

            return View(branch);
        }

        // 5. Delete Branch
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var branch = await _branchRepository.GetBranchByIdAsync(id);

                if (branch == null)
                    return NotFound();

                await _branchRepository.DeleteBranchAsync(id);

                TempData["SuccessMessage"] = "Branch deleted successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting branch.");

                TempData["ErrorMessage"] =
                    "Unable to delete branch. " +
                    ex.GetBaseException().Message;

                return RedirectToAction(nameof(Index));
            }
        }
    }
}
