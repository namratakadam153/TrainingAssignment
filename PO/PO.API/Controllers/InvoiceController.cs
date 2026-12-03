
using Microsoft.AspNetCore.Mvc;
using PO.API.DTOs;
using PO.Application.Services;
using PO.Models;

namespace PO.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly InvoiceService _service;

        public InvoiceController(InvoiceService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllInvoices()
        {
            var invoices = await _service.GetAllInvoicesAsync();
            return Ok(invoices);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetInvoiceById(int id)
        {
            var invoice = await _service.GetInvoiceByIdAsync(id);

            if (invoice == null)
                return NotFound();

            return Ok(invoice);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddInvoice(InvoiceRequest request)
        {
            var invoice = new Invoice
            {
                InvoiceDate = request.InvoiceDate,
                OrderId = request.OrderId
            };

            await _service.AddInvoiceAsync(invoice);

            return Ok("Invoice added successfully.");
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateInvoice(int id, InvoiceRequest request)
        {
            var invoice = new Invoice
            {
                InvoiceDate = request.InvoiceDate,
                OrderId = request.OrderId
            };

            await _service.UpdateInvoiceAsync(id, invoice);

            return Ok("Invoice updated successfully.");
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteInvoice(int id)
        {
            await _service.DeleteInvoiceAsync(id);

            return Ok("Invoice deleted successfully.");
        }
    }
}
