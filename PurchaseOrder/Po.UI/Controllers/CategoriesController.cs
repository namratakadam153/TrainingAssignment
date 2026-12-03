using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Po.Repository.Interfaces;

namespace Po.UI.Controllers;

public class CategoriesController(
    ICategoryRepository categories,
    ILogger<CategoriesController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            return View(await categories.GetAllAsync());
        }
        catch (DbUpdateException exception)
        {
            return DatabaseError("load categories", exception);
        }
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (!ModelState.IsValid)
        {
            return View(category);
        }

        try
        {
            await categories.AddAsync(category);
            TempData["Success"] = "Category created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Unable to create category.");
            TempData["Error"] = "The category could not be saved. Please try again.";
            ModelState.AddModelError(string.Empty, "The category could not be saved. Please try again.");
            return View(category);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return BadRequest();
        }

        try
        {
            var category = await categories.GetByIdAsync(id.Value);
            return category is null ? NotFound() : View(category);
        }
        catch (DbUpdateException exception)
        {
            return DatabaseError("load category details", exception);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return BadRequest();
        }

        try
        {
            var category = await categories.GetByIdAsync(id.Value);
            return category is null ? NotFound() : View(category);
        }
        catch (DbUpdateException exception)
        {
            return DatabaseError("load category for editing", exception);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        if (id != category.CategoryId)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(category);
        }

        try
        {
            if (await categories.GetByIdAsync(id) is null)
            {
                return NotFound();
            }

            await categories.UpdateAsync(category);
            TempData["Success"] = "Category updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Unable to update category {CategoryId}.", id);
            TempData["Error"] = "The category could not be saved. Please try again.";
            ModelState.AddModelError(string.Empty, "The category could not be saved. Please try again.");
            return View(category);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return BadRequest();
        }

        try
        {
            var category = await categories.GetByIdAsync(id.Value);
            return category is null ? NotFound() : View(category);
        }
        catch (DbUpdateException exception)
        {
            return DatabaseError("load category for deletion", exception);
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await categories.DeleteAsync(id);
            TempData["Success"] = "Category deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException exception)
        {
            logger.LogWarning(exception, "Category {CategoryId} cannot be deleted because it has products.", id);
            TempData["Error"] = exception.Message;
            return RedirectToAction(nameof(Delete), new { id });
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Unable to delete category {CategoryId}.", id);
            TempData["Error"] = "The category could not be deleted because it is referenced by other records.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    private IActionResult DatabaseError(string operation, DbUpdateException exception)
    {
        logger.LogError(exception, "Unable to {Operation}.", operation);
        TempData["Error"] = "A database error occurred. Please try again later.";
        return StatusCode(StatusCodes.Status500InternalServerError);
    }
}
