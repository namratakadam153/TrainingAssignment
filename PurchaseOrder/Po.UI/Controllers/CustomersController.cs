using Entities;
using Po.Repository.Interfaces;

namespace Po.UI.Controllers;

public sealed class CustomersController(
    ICustomerRepository repository,
    ILogger<CustomersController> logger) : CrudController<Customer>(repository, logger)
{
    protected override int GetEntityId(Customer entity) => entity.CustomerId;
}
