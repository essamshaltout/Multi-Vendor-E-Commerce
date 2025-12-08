using Multi_Vendor_E_Commerce.Enums;

namespace Multi_Vendor_E_Commerce.Data.Entites
{
    public class Product
    {
        public Product() { }

        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Stock {  get; set; }
        public int Price { get; set; }
        public ProductStatus Status { get; set; }
        public DateTime CreatedAt {  get; set; }
        public DateTime UpdatedAt { get; set; }

        // F_K
        public int VendorId { set; get; }
        public int CategoryId { set; get; }

        public virtual ICollection<ProductImage> ProductImages { set; get; } = new List<ProductImage>();
        public virtual ICollection<ProductReview> ProductReviews { set; get; } = new List<ProductReview>();
        public virtual ICollection<OrderItem> OrderItems { set; get; } = new List<OrderItem>();
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();


        public virtual Vendor Vendor { set; get; }
        public virtual Category Category { set; get; }





    }
}