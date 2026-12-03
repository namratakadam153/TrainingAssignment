
using PO.Models;

namespace PO.Application.Contracts
{
    public interface IInvoiceRepository
    {
        Task<IEnumerable<Invoice>> GetAllInvoicesAsync();

        Task<Invoice> GetInvoiceByIdAsync(int id);

        Task AddInvoiceAsync(Invoice invoice);

        Task UpdateInvoiceAsync(int id, Invoice invoice);

        Task DeleteInvoiceAsync(int id);
    }
}
