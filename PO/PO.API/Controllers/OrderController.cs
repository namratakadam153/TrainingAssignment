
using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.API.DTOs;
using PO.Models;

namespace PO.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderService _service;

        public OrderController(OrderService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _service.GetAllOrdersAsync();
            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _service.GetOrderByIdAsync(id);

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddOrder(OrderRequest request)
        {
            var order = new Order
            {
                OrderDate = request.OrderDate,
                ShippedDate = request.ShippedDate,
                TotalAmount = request.TotalAmount,
                CustomerPersonId = request.CustomerPersonId,
                EmployeeId = request.EmployeeId,
                ShipperId = request.ShipperId
            };

            await _service.AddOrderAsync(order);

            return Ok("Order added successfully.");
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateOrder(int id, OrderRequest request)
        {
            var order = new Order
            {
                OrderDate = request.OrderDate,
                ShippedDate = request.ShippedDate,
                TotalAmount = request.TotalAmount,
                CustomerPersonId = request.CustomerPersonId,
                EmployeeId = request.EmployeeId,
                ShipperId = request.ShipperId
            };

            await _service.UpdateOrderAsync(id, order);

            return Ok("Order updated successfully.");
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            await _service.DeleteOrderAsync(id);
            return Ok("Order deleted successfully.");
        }
    }
}
