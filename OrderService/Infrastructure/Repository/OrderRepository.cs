using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;
using OrderService.Domain.Interface;
using OrderService.Infrastructure.Data;

namespace OrderService.Infrastructure.Repository
{
    public class OrderRepository: IOrderRepository

    {
        private readonly OrderDbContext _context;
        public OrderRepository(OrderDbContext context)
        {
            _context = context;
        }
        public async Task<List<Order>> GetAll()
        {
            return await _context.Orders.ToListAsync();
        }

        public async  Task Add(Order order)
        {
            try { 
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                return;
            }
        }

      
    }
}
