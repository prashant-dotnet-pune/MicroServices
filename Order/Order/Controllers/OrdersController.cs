using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Order.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetOrders()
        {
            return Ok(new[] { "Order1", "Order2", "Order3" });
        }
        [HttpGet("{id}")]
        public IActionResult GetOrderById(int id)
        {
            return Ok($"Order{id}");
        }
    }
}
