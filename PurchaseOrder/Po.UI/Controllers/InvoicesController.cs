using Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using Po.Repository.Interfaces;

namespace Po.UI.Controllers;

public sealed class InvoicesController(
    IInvoiceRepository repository,
    IOrderRepository orders,
    ILogger<InvoicesController> logger) : CrudController<Invoice>(repository, logger)
{
    protected override int GetEntityId(Invoice entity) => entity.InvoiceId;

    protected override async Task PrepareFormAsync(Invoice? entity = null) =>
        ViewBag.OrderId = new SelectList(await orders.GetAllAsync(), "OrderId", "OrderId", entity?.OrderId);
}
