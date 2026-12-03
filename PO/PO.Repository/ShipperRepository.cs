using Microsoft.EntityFrameworkCore;
using PO.Application.Contracts;
using PO.DAL;
using PO.Models;

namespace PO.Repository.Repositories
{
    public class ShipperRepository : IShipperRepository
    {
        private readonly PODbContext _context;

        public ShipperRepository(PODbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Shipper>> GetAllShippersAsync()
        {
            return await _context.Shippers.ToListAsync();
        }

        public async Task<Shipper> GetShipperByIdAsync(int id)
        {
            return await _context.Shippers.FindAsync(id);
        }

        public async Task AddShipperAsync(Shipper shipper)
        {
            _context.Shippers.Add(shipper);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateShipperAsync(int id, Shipper shipper)
        {
            shipper.ShipperId = id;
            _context.Shippers.Update(shipper);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteShipperAsync(int id)
        {
            var shipper = await _context.Shippers.FindAsync(id);

            if (shipper != null)
            {
                _context.Shippers.Remove(shipper);
                await _context.SaveChangesAsync();
            }
        }
    }
}