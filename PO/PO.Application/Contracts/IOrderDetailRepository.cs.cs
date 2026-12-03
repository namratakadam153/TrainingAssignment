
using PO.Models;

namespace PO.Application.Contracts
{
    public interface IOrderDetailRepository
    {
        Task<IEnumerable<OrderDetail>> GetAllOrderDetailsAsync();

        Task<OrderDetail> GetOrderDetailAsync(int orderId, int productId);

        Task AddOrderDetailAsync(OrderDetail orderDetail);

        Task UpdateOrderDetailAsync(int orderId, int productId, OrderDetail orderDetail);

        Task DeleteOrderDetailAsync(int orderId, int productId);
    }
}
