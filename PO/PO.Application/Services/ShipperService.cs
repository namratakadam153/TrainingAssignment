using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services
{
    public class ShipperService : IShipperRepository
    {
        private readonly IShipperRepository _repository;

        public ShipperService(IShipperRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Shipper>> GetAllShippersAsync()
        {
            return await _repository.GetAllShippersAsync();
        }

        public async Task<Shipper> GetShipperByIdAsync(int id)
        {
            return await _repository.GetShipperByIdAsync(id);
        }

        public async Task AddShipperAsync(Shipper shipper)
        {
            await _repository.AddShipperAsync(shipper);
        }

        public async Task UpdateShipperAsync(int id, Shipper shipper)
        {
            await _repository.UpdateShipperAsync(id, shipper);
        }

        public async Task DeleteShipperAsync(int id)
        {
            await _repository.DeleteShipperAsync(id);
        }
    }
}