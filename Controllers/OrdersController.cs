using Microsoft.AspNetCore.Mvc;
using Multi_Vendor_E_Commerce.Data.DTOs;
using Multi_Vendor_E_Commerce.Data.Entites;

namespace Multi_Vendor_E_Commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{userId}")]
        public ActionResult<IEnumerable<Order>> GetOrders(int userId)
        {
            return Ok(_context.Orders.Where(o => o.UserId == userId).ToList());
        }

        [HttpPost]
        public ActionResult CreateOrder(OrderDTO dto)
        {
            var order = new Order
            {
                UserId = dto.UserId,
                TotalAmount = dto.TotalAmount,
                OrderStatus = dto.OrderStatus,
                PaymentStatus = dto.PaymentStatus,
                CreatedAt = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            _context.SaveChanges();
            return Ok();
        }

        [HttpPut("{id}/status")]
        public ActionResult UpdateOrderStatus(int id, [FromBody] string status)
        {
            var order = _context.Orders.SingleOrDefault(o => o.OrderId == id);
            if (order == null)
                return NotFound();

            order.OrderStatus = status;
            _context.SaveChanges();
            return Ok();
        }
    }
}
