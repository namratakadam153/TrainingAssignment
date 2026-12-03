using Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using Po.Repository.Interfaces;

namespace Po.UI.Controllers;

public sealed class OrdersController(
    IOrderRepository repository,
    ICustomerRepository customers,
    IEmployeeRepository employees,
    IShipperRepository shippers,
    ILogger<OrdersController> logger) : CrudController<Order>(repository, logger)
{
    protected override int GetEntityId(Order entity) => entity.OrderId;

    protected override async Task PrepareFormAsync(Order? entity = null)
    {
        var customerItems = (await customers.GetAllAsync()).Select(customer =>
            new SelectListItem($"{customer.FirstName} {customer.LastName}", customer.CustomerId.ToString(), customer.CustomerId == entity?.CustomerId));
        var employeeItems = (await employees.GetAllAsync()).Select(employee =>
            new SelectListItem($"{employee.FirstName} {employee.LastName}", employee.EmployeeId.ToString(), employee.EmployeeId == entity?.EmployeeId));

        ViewBag.CustomerId = customerItems;
        ViewBag.EmployeeId = employeeItems;
        ViewBag.ShipperId = new SelectList(await shippers.GetAllAsync(), "ShipperId", "CompanyName", entity?.ShipperId);
    }
}
