using OrderService.Domain.Entities;

namespace OrderService.Domain.Interface
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAll();

        Task Add(Order order);
    }
}
