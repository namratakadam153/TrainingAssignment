using PO.Models;

namespace PO.Application.Contracts
{
    public interface IShipperRepository
    {
        Task<IEnumerable<Shipper>> GetAllShippersAsync();

        Task<Shipper> GetShipperByIdAsync(int id);

        Task AddShipperAsync(Shipper shipper);

        Task UpdateShipperAsync(int id, Shipper shipper);

        Task DeleteShipperAsync(int id);
    }
}