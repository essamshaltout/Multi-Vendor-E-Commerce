using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Multi_Vendor_E_Commerce.Data.DTOs;
using Multi_Vendor_E_Commerce.Data.Entites;

namespace Multi_Vendor_E_Commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VendorsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Vendor>> GetVendors()
        {
            return Ok(_context.Vendors.ToList());
        }

        [HttpGet("{id}")]
        public ActionResult<Vendor> GetVendor(int id)
        {
            var vendor = _context.Vendors.SingleOrDefault(v => v.VendorId == id);
            if(vendor == null)
                return NotFound();
            else
                return Ok(vendor);
        }

        [HttpPost]
        public ActionResult CreateVendor([FromBody] VendorDTO vendorDTO)
        {
            var vendor = new Vendor
            {
                Name = vendorDTO.Name,
                Description = vendorDTO.Description,
                Address = vendorDTO.Address,
                Status = vendorDTO.Status,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                UserId = vendorDTO.UserId
            };
            _context.Vendors.Add(vendor);
            _context.SaveChanges();
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult EditVendor([FromBody] VendorDTO vendorDTO, int id)
        {
            var vendor = _context.Vendors.SingleOrDefault(v => v.VendorId == id);
            vendor.Name = vendorDTO.Name;
            vendor.Description = vendorDTO.Description;
            vendor.Address = vendorDTO.Address;
            vendor.Status = vendorDTO.Status;
            vendor.UpdatedAt = DateTime.UtcNow;
            _context.SaveChanges();
            return Ok();
        }

        [HttpPut("{id}/status")]
        public ActionResult EditVendorStatus(int id, [FromBody] String status)
        {
            var vendor = _context.Vendors.SingleOrDefault(v => v.VendorId == id);
            if (vendor == null)
                return NotFound();
            else
            {
                vendor.Status = status;
                vendor.UpdatedAt = DateTime.UtcNow;
                _context.SaveChanges();
                return Ok();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteVendor(int id)
        {
            var vendor = _context.Vendors.SingleOrDefault(v => v.VendorId == id);
            _context.Vendors.Remove(vendor);
            _context.SaveChanges();
            return Ok();
        }

        [HttpGet("{id}/products")]
        public ActionResult<IEnumerable<Product>> GetVendorProducts(int id)
        {
            var vendor = _context.Vendors.SingleOrDefault(v => v.VendorId == id);
            if (vendor == null)
                return NotFound();
            else
            {
                return _context.Products.Where(v => v.VendorId == id).ToList();
            }
        }

    }
}