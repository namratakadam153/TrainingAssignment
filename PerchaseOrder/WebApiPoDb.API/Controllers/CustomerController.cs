using Microsoft.AspNetCore.Mvc;
using WebApiPoDb.Application.Contracts;
using WebApiPoDb.Models.Entities;

namespace WebApiPoDb.API.Controllers;

[ApiController]
[Route("api/customer")]
public class CustomerController(ICustomerService customerService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<Customer>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Customer>>> GetAllCustomersAsync()
    {
        return Ok(await customerService.GetAllCustomersAsync());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<Customer>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Customer>> GetCustomerByIdAsync(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Customer ID must be greater than zero.");
        }

        var customer = await customerService.GetCustomerByIdAsync(id);
        return customer is null ? NotFound() : Ok(customer);
    }

    [HttpGet("city/{city}")]
    [ProducesResponseType<IReadOnlyList<Customer>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<Customer>>> GetCustomersByCityAsync(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            return BadRequest("City must not be empty.");
        }

        return Ok(await customerService.GetCustomersByCityAsync(city));
    }
}
