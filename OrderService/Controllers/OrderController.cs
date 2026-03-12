using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application;
using OrderService.Domain.Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class OrderController : ControllerBase
    {
        private readonly OrderServices _service;

        public OrderController(OrderServices service)
        {
            _service = service;
        }

        [HttpGet("GetOrder")]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetOrders());
        }

        [HttpPost("CreateOrder")]
        public async Task<IActionResult> Create(Order order)
        {
            await _service.CreateOrder(order);
            return Ok(order);
        }
    }
}
