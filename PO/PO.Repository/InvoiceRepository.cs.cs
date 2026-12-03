
using Microsoft.EntityFrameworkCore;
using PO.Application.Contracts;
using PO.DAL;
using PO.Models;

namespace PO.Repository.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly PODbContext _context;

        public InvoiceRepository(PODbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Invoice>> GetAllInvoicesAsync()
        {
            return await _context.Invoices
                .Include(i => i.Order)
                .ToListAsync();
        }

        public async Task<Invoice> GetInvoiceByIdAsync(int id)
        {
            return await _context.Invoices
                .Include(i => i.Order)
                .FirstOrDefaultAsync(i => i.InvoiceId == id);
        }

        public async Task AddInvoiceAsync(Invoice invoice)
        {
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateInvoiceAsync(int id, Invoice invoice)
        {
            var existingInvoice = await _context.Invoices.FindAsync(id);

            if (existingInvoice != null)
            {
                existingInvoice.InvoiceDate = invoice.InvoiceDate;
                existingInvoice.OrderId = invoice.OrderId;

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteInvoiceAsync(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);

            if (invoice != null)
            {
                _context.Invoices.Remove(invoice);
                await _context.SaveChangesAsync();
            }
        }
    }
}
