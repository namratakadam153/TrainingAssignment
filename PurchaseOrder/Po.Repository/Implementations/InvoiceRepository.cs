using DAL;
using Entities;
using Microsoft.EntityFrameworkCore;
using Po.Repository.Interfaces;

namespace Po.Repository.Implementations;

public sealed class InvoiceRepository(PoDbContext context) : Repository<Invoice>(context), IInvoiceRepository
{
    protected override IQueryable<Invoice> Query => Set.Include(invoice => invoice.Order);
}
