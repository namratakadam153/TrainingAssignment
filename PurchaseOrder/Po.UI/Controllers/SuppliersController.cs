using Entities;
using Po.Repository.Interfaces;

namespace Po.UI.Controllers;

public sealed class SuppliersController(
    ISupplierRepository repository,
    ILogger<SuppliersController> logger) : CrudController<Supplier>(repository, logger)
{
    protected override int GetEntityId(Supplier entity) => entity.SupplierId;
}
