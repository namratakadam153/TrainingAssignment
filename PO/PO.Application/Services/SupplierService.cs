using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services
{
    public class SupplierService : ISupplierRepository
    {
        private readonly ISupplierRepository _repository;

        public SupplierService(ISupplierRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Supplier>> GetAllSuppliersAsync()
        {
            return await _repository.GetAllSuppliersAsync();
        }

        public async Task<Supplier> GetSupplierByIdAsync(int id)
        {
            return await _repository.GetSupplierByIdAsync(id);
        }

        public async Task AddSupplierAsync(Supplier supplier)
        {
            await _repository.AddSupplierAsync(supplier);
        }

        public async Task UpdateSupplierAsync(int id, Supplier supplier)
        {
            await _repository.UpdateSupplierAsync(id, supplier);
        }

        public async Task DeleteSupplierAsync(int id)
        {
            await _repository.DeleteSupplierAsync(id);
        }
    }
}