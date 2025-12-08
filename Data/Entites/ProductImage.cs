namespace Multi_Vendor_E_Commerce.Data.Entites
{
    public class ProductImage
    {
        public ProductImage() { }
        public int ProductImageId { get; set; }
        public string Url { get; set; }
        public DateTime CreatedAt { get; set; }

        // F_K

        public int ProductId { set; get; }
        public virtual Product Product { set; get; }

    }
}