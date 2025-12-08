using Multi_Vendor_E_Commerce.Enums;

namespace Multi_Vendor_E_Commerce.Data.Entites
{
    public class Order
    {
        public Order() { }

        public int OrderId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int TotalAmount { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public OrderStatus OrderStatus { get; set; }

        // F_K
        public int UserId { get; set; }
        public int PaymentId { get; set; }

        public virtual ICollection<OrderItem> OrderItems { set; get; } = new List<OrderItem>();
        public virtual User User { set; get; }
        public Payment Payment { get; set; }



    }
}
