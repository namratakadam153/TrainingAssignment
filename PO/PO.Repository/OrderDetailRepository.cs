
using Microsoft.EntityFrameworkCore;
using PO.Application.Contracts;
using PO.DAL;
using PO.Models;

namespace PO.Repository.Repositories
{
    public class OrderDetailRepository : IOrderDetailRepository
    {
        private readonly PODbContext _context;

        public OrderDetailRepository(PODbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OrderDetail>> GetAllOrderDetailsAsync()
        {
            return await _context.OrderDetails
                .Include(od => od.Order)
                .Include(od => od.Product)
                .ToListAsync();
        }

        public async Task<OrderDetail> GetOrderDetailAsync(int orderId, int productId)
        {
            return await _context.OrderDetails
                .Include(od => od.Order)
                .Include(od => od.Product)
                .FirstOrDefaultAsync(od =>
                    od.OrderId == orderId && od.ProductId == productId);
        }

        public async Task AddOrderDetailAsync(OrderDetail orderDetail)
        {
            _context.OrderDetails.Add(orderDetail);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateOrderDetailAsync(
            int orderId, int productId, OrderDetail orderDetail)
        {
            var existing = await _context.OrderDetails.FindAsync(orderId, productId);

            if (existing != null)
            {
                existing.Quantity = orderDetail.Quantity;
                existing.UnitPrice = orderDetail.UnitPrice;

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteOrderDetailAsync(int orderId, int productId)
        {
            var orderDetail = await _context.OrderDetails.FindAsync(orderId, productId);

            if (orderDetail != null)
            {
                _context.OrderDetails.Remove(orderDetail);
                await _context.SaveChangesAsync();
            }
        }
    }
}
