
using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services
{
    public class OrderDetailService : IOrderDetailRepository
    {
        private readonly IOrderDetailRepository _repository;

        public OrderDetailService(IOrderDetailRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<OrderDetail>> GetAllOrderDetailsAsync()
        {
            return await _repository.GetAllOrderDetailsAsync();
        }

        public async Task<OrderDetail> GetOrderDetailAsync(int orderId, int productId)
        {
            return await _repository.GetOrderDetailAsync(orderId, productId);
        }

        public async Task AddOrderDetailAsync(OrderDetail orderDetail)
        {
            await _repository.AddOrderDetailAsync(orderDetail);
        }

        public async Task UpdateOrderDetailAsync(
            int orderId, int productId, OrderDetail orderDetail)
        {
            await _repository.UpdateOrderDetailAsync(orderId, productId, orderDetail);
        }

        public async Task DeleteOrderDetailAsync(int orderId, int productId)
        {
            await _repository.DeleteOrderDetailAsync(orderId, productId);
        }
    }
}
