using PO.Models;

namespace PO.Application.Contracts
{
    public interface ISupplierRepository
    {
        Task<IEnumerable<Supplier>> GetAllSuppliersAsync();

        Task<Supplier> GetSupplierByIdAsync(int id);

        Task AddSupplierAsync(Supplier supplier);

        Task UpdateSupplierAsync(int id, Supplier supplier);

        Task DeleteSupplierAsync(int id);
    }
}