using Multi_Vendor_E_Commerce.Enums;

namespace Multi_Vendor_E_Commerce.Data.Entites
{
    public class Payment
    {
        public Payment() { }

        public int PaymentId { get; set; }
        public int Amount { get; set; }
        public string TransactionRef { get; set; }
        public DateTime PaidAt { get; set; }
        public PaymentStatus PaymentStatus { get; set; }

        // F_K

        public int OrderId { get; set; }
        public virtual Order Order { get; set; }

    }
}