using OrderService.Domain.Entities;
using OrderService.Domain.Interface;

namespace OrderService.Application
{
    public class OrderServices
    {
        private readonly IOrderRepository _repo;

        public OrderServices(IOrderRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Order>> GetOrders()
        {
            return await _repo.GetAll();
        }

        public async Task CreateOrder(Order order)
        {
            order.CreatedDate = DateTime.UtcNow;
            await _repo.Add(order);
        }
    }
}
