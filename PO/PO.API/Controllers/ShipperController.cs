using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipperController : ControllerBase
    {
        private readonly ShipperService _shipperService;

        public ShipperController(ShipperService shipperService)
        {
            _shipperService = shipperService;
        }

        // GET: api/Shipper
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllShippers()
        {
            var shippers = await _shipperService.GetAllShippersAsync();
            return Ok(shippers);
        }

        // GET: api/Shipper/1
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetShipperById(int id)
        {
            var shipper = await _shipperService.GetShipperByIdAsync(id);

            if (shipper == null)
                return NotFound("Shipper not found.");

            return Ok(shipper);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> AddShipper(Shipper shipper)
        {
            if (shipper == null)
                return BadRequest("Shipper details are required.");

            await _shipperService.AddShipperAsync(shipper);

            return Ok("Shipper added successfully.");
        }

        // PUT: api/Shipper/1
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateShipper(int id, Shipper shipper)
        {
            if (shipper == null)
                return BadRequest("Shipper details are required.");

            await _shipperService.UpdateShipperAsync(id, shipper);

            return Ok("Shipper updated successfully.");
        }

        // DELETE: api/Shipper/1
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteShipper(int id)
        {
            await _shipperService.DeleteShipperAsync(id);

            return Ok("Shipper deleted successfully.");
        }
    }
}