using Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using Po.Repository.Interfaces;

namespace Po.UI.Controllers;

public sealed class OrderDetailsController(
    IOrderDetailsRepository repository,
    IOrderRepository orders,
    IProductRepository products,
    ILogger<OrderDetailsController> logger) : CrudController<OrderDetails>(repository, logger)
{
    protected override int GetEntityId(OrderDetails entity) => entity.OrderDetailsId;

    protected override async Task PrepareFormAsync(OrderDetails? entity = null)
    {
        ViewBag.OrderId = new SelectList(await orders.GetAllAsync(), "OrderId", "OrderId", entity?.OrderId);
        ViewBag.ProductId = new SelectList(await products.GetAllAsync(), "ProductId", "ProductName", entity?.ProductId);
    }
}
