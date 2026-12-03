using Entities;
using Po.Repository.Interfaces;

namespace Po.UI.Controllers;

public sealed class EmployeesController(
    IEmployeeRepository repository,
    ILogger<EmployeesController> logger) : CrudController<Employee>(repository, logger)
{
    protected override int GetEntityId(Employee entity) => entity.EmployeeId;
}
