namespace Multi_Vendor_E_Commerce.Data.DTOs
{
    public class ProductDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public int Stock { get; set; }
        public int VendorId { get; set; }
        public int CategoryId { get; set; }
        public string Status { get; set; }
    }
}
