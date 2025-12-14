using Microsoft.AspNetCore.Mvc;
using Multi_Vendor_E_Commerce.Data.DTOs;
using Multi_Vendor_E_Commerce.Data.Entites;

namespace Multi_Vendor_E_Commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CartItemsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{userId}")]
        public ActionResult<IEnumerable<CartItem>> GetCart(int userId)
        {
            return Ok(_context.CartItems.Where(c => c.UserId == userId).ToList());
        }

        [HttpPost]
        public ActionResult AddToCart(CartItemDTO dto)
        {
            var cartItem = new CartItem
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UserId = dto.UserId
            };

            _context.CartItems.Add(cartItem);
            _context.SaveChanges();
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult UpdateCartItem(int id, CartItemDTO dto)
        {
            var item = _context.CartItems.SingleOrDefault(c => c.CartItemId == id);
            if (item == null)
                return NotFound();

            item.Quantity = dto.Quantity;
            _context.SaveChanges();
            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult RemoveFromCart(int id)
        {
            var item = _context.CartItems.SingleOrDefault(c => c.CartItemId == id);
            if (item == null)
                return NotFound();

            _context.CartItems.Remove(item);
            _context.SaveChanges();
            return Ok();
        }
    }
}
