namespace Multi_Vendor_E_Commerce.Data.DTOs
{
    public class OrderDTO
    {
        public int UserId { get; set; }
        public int TotalAmount { get; set; }
        public string PaymentStatus { get; set; }
        public string OrderStatus { get; set; }

    }
}
