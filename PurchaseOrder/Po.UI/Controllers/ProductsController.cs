using Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using Po.Repository.Interfaces;

namespace Po.UI.Controllers;

public sealed class ProductsController(
    IProductRepository repository,
    ICategoryRepository categories,
    ISupplierRepository suppliers,
    ILogger<ProductsController> logger) : CrudController<Product>(repository, logger)
{
    protected override int GetEntityId(Product entity) => entity.ProductId;

    protected override async Task PrepareFormAsync(Product? entity = null)
    {
        ViewBag.CategoryId = new SelectList(await categories.GetAllAsync(), "CategoryId", "CategoryName", entity?.CategoryId);
        ViewBag.SupplierId = new SelectList(await suppliers.GetAllAsync(), "SupplierId", "CompanyName", entity?.SupplierId);
    }
}
