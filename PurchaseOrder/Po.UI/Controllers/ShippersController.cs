using Entities;
using Po.Repository.Interfaces;

namespace Po.UI.Controllers;

public sealed class ShippersController(
    IShipperRepository repository,
    ILogger<ShippersController> logger) : CrudController<Shipper>(repository, logger)
{
    protected override int GetEntityId(Shipper entity) => entity.ShipperId;
}
