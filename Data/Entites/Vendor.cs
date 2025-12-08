using Multi_Vendor_E_Commerce.Enums;

namespace Multi_Vendor_E_Commerce.Data.Entites
{
    public class Vendor
    {
        public Vendor() { }

        public int VendorId { set; get; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public VendorStatus Status { get; set; }
        public DateTime CreatedAt { set; get; }
        public DateTime UpdatedAt { set; get; }

        // F_K
        public int UserId { set; get; }

        public virtual User User { get; set; }
        public virtual ICollection<Product> Products { set; get; } = new List<Product>();
        public virtual ICollection<OrderItem> OrderItems { set; get; } = new List<OrderItem>();


    }
}