using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Po.Repository.Interfaces;

namespace Po.UI.Controllers;

public abstract class CrudController<TEntity>(
    IRepository<TEntity> repository,
    ILogger logger) : Controller where TEntity : class, new()
{
    protected abstract int GetEntityId(TEntity entity);
    protected virtual Task PrepareFormAsync(TEntity? entity = null) => Task.CompletedTask;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            return View(await repository.GetAllAsync());
        }
        catch (DbException exception)
        {
            return DatabaseError("load records", exception);
        }
        catch (DbUpdateException exception)
        {
            return DatabaseError("load records", exception);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PrepareFormAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TEntity entity)
    {
        if (!ModelState.IsValid)
        {
            await PrepareFormAsync(entity);
            return View(entity);
        }

        try
        {
            await repository.AddAsync(entity);
            TempData["Success"] = $"{typeof(TEntity).Name} created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Unable to create {EntityType}.", typeof(TEntity).Name);
            TempData["Error"] = "The record could not be saved. Check its values and related records.";
            ModelState.AddModelError(string.Empty, "The record could not be saved. Check its values and related records.");
            await PrepareFormAsync(entity);
            return View(entity);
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
            var entity = await repository.GetByIdAsync(id.Value);
            return entity is null ? NotFound() : View(entity);
        }
        catch (DbException exception)
        {
            return DatabaseError("load record details", exception);
        }
        catch (DbUpdateException exception)
        {
            return DatabaseError("load record details", exception);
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
            var entity = await repository.GetByIdAsync(id.Value);
            if (entity is null)
            {
                return NotFound();
            }

            await PrepareFormAsync(entity);
            return View(entity);
        }
        catch (DbException exception)
        {
            return DatabaseError("load record for editing", exception);
        }
        catch (DbUpdateException exception)
        {
            return DatabaseError("load record for editing", exception);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TEntity entity)
    {
        if (id != GetEntityId(entity))
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await PrepareFormAsync(entity);
            return View(entity);
        }

        try
        {
            if (await repository.GetByIdAsync(id) is null)
            {
                return NotFound();
            }

            await repository.UpdateAsync(entity);
            TempData["Success"] = $"{typeof(TEntity).Name} updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Unable to update {EntityType} {EntityId}.", typeof(TEntity).Name, id);
            TempData["Error"] = "The record could not be saved. Check its values and related records.";
            ModelState.AddModelError(string.Empty, "The record could not be saved. Check its values and related records.");
            await PrepareFormAsync(entity);
            return View(entity);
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
            var entity = await repository.GetByIdAsync(id.Value);
            return entity is null ? NotFound() : View(entity);
        }
        catch (DbException exception)
        {
            return DatabaseError("load record for deletion", exception);
        }
        catch (DbUpdateException exception)
        {
            return DatabaseError("load record for deletion", exception);
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await repository.DeleteAsync(id);
            TempData["Success"] = $"{typeof(TEntity).Name} deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException exception)
        {
            logger.LogWarning(exception, "Unable to delete {EntityType} {EntityId} because dependents exist.", typeof(TEntity).Name, id);
            TempData["Error"] = exception.Message;
            return RedirectToAction(nameof(Delete), new { id });
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Unable to delete {EntityType} {EntityId}.", typeof(TEntity).Name, id);
            TempData["Error"] = "The record could not be deleted because it is referenced by other records.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    private IActionResult DatabaseError(string operation, Exception exception)
    {
        logger.LogError(exception, "Unable to {Operation} for {EntityType}.", operation, typeof(TEntity).Name);
        TempData["Error"] = "A database error occurred. Please try again later.";
        return StatusCode(StatusCodes.Status500InternalServerError);
    }
}
