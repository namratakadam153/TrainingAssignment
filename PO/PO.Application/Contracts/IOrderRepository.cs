using PO.Models;

namespace PO.Application.Contracts
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllOrdersAsync();

        Task<Order> GetOrderByIdAsync(int id);

        Task AddOrderAsync(Order order);

        Task UpdateOrderAsync(int id, Order order);

        Task DeleteOrderAsync(int id);
    }
}