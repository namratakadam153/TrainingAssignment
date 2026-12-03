using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services
{
    public class OrderService : IOrderRepository
    {
        private readonly IOrderRepository _repository;

        public OrderService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await _repository.GetAllOrdersAsync();
        }

        public async Task<Order> GetOrderByIdAsync(int id)
        {
            return await _repository.GetOrderByIdAsync(id);
        }

        public async Task AddOrderAsync(Order order)
        {
            await _repository.AddOrderAsync(order);
        }

        public async Task UpdateOrderAsync(int id, Order order)
        {
            await _repository.UpdateOrderAsync(id, order);
        }

        public async Task DeleteOrderAsync(int id)
        {
            await _repository.DeleteOrderAsync(id);
        }
    }
}