using DAL;
using Entities;
using Microsoft.EntityFrameworkCore;
using Po.Repository.Interfaces;

namespace Po.Repository.Implementations;

public sealed class ShipperRepository(PoDbContext context) : Repository<Shipper>(context), IShipperRepository
{
    protected override IQueryable<Shipper> Query => Set.Include(shipper => shipper.Orders);

    protected override Task<bool> HasDependentsAsync(int id) =>
        Context.Orders.AnyAsync(order => order.ShipperId == id);
}
