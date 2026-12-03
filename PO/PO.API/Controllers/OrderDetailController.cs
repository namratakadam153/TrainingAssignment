
using Microsoft.AspNetCore.Mvc;
using PO.API.DTOs;
using PO.Application.Services;
using PO.Models;

namespace PO.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailController : ControllerBase
    {
        private readonly OrderDetailService _service;

        public OrderDetailController(OrderDetailService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllOrderDetails()
        {
            var details = await _service.GetAllOrderDetailsAsync();
            return Ok(details);
        }

        [HttpGet("{orderId:int}/{productId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrderDetail(int orderId, int productId)
        {
            var detail = await _service.GetOrderDetailAsync(orderId, productId);

            if (detail == null)
                return NotFound();

            return Ok(detail);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddOrderDetail(OrderDetailRequest request)
        {
            var orderDetail = new OrderDetail
            {
                OrderId = request.OrderId,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice
            };

            await _service.AddOrderDetailAsync(orderDetail);

            return Ok("Order detail added successfully.");
        }

        [HttpPut("{orderId:int}/{productId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateOrderDetail(
            int orderId, int productId, OrderDetailRequest request)
        {
            var orderDetail = new OrderDetail
            {
                OrderId = orderId,
                ProductId = productId,
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice
            };

            await _service.UpdateOrderDetailAsync(orderId, productId, orderDetail);

            return Ok("Order detail updated successfully.");
        }

        [HttpDelete("{orderId:int}/{productId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteOrderDetail(int orderId, int productId)
        {
            await _service.DeleteOrderDetailAsync(orderId, productId);

            return Ok("Order detail deleted successfully.");
        }
    }
}
