namespace Multi_Vendor_E_Commerce.Data.DTOs
{
    public class PaymentDTO
    {
        public int OrderId { get; set; }
        public int Amount { get; set; }
        public string Status { get; set; }
        public string TransactionRef { get; set; }
    }
}
