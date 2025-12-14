using Microsoft.AspNetCore.Mvc;
using Multi_Vendor_E_Commerce.Data.DTOs;
using Multi_Vendor_E_Commerce.Data.Entites;

namespace Multi_Vendor_E_Commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PaymentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public ActionResult CreatePayment(PaymentDTO dto)
        {
            var payment = new Payment
            {
                OrderId = dto.OrderId,
                Amount = dto.Amount,
                PaymentStatus = dto.Status,
                TransactionRef = dto.TransactionRef,
                PaidAt = DateTime.UtcNow
            };

            _context.Payments.Add(payment);
            _context.SaveChanges();
            return Ok();
        }

        [HttpGet("{orderId}")]
        public ActionResult<Payment> GetPayment(int orderId)
        {
            var payment = _context.Payments.SingleOrDefault(p => p.OrderId == orderId);
            if (payment == null)
                return NotFound();

            return Ok(payment);
        }
    }
}
