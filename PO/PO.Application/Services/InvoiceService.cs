
using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services
{
    public class InvoiceService : IInvoiceRepository
    {
        private readonly IInvoiceRepository _repository;

        public InvoiceService(IInvoiceRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Invoice>> GetAllInvoicesAsync()
        {
            return await _repository.GetAllInvoicesAsync();
        }

        public async Task<Invoice> GetInvoiceByIdAsync(int id)
        {
            return await _repository.GetInvoiceByIdAsync(id);
        }

        public async Task AddInvoiceAsync(Invoice invoice)
        {
            await _repository.AddInvoiceAsync(invoice);
        }

        public async Task UpdateInvoiceAsync(int id, Invoice invoice)
        {
            await _repository.UpdateInvoiceAsync(id, invoice);
        }

        public async Task DeleteInvoiceAsync(int id)
        {
            await _repository.DeleteInvoiceAsync(id);
        }
    }
}
