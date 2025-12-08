namespace Multi_Vendor_E_Commerce.Data.Entites
{
    public class CartItem
    {
        public CartItem() { }
        public int CartItemId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int Quantity { get; set; }

        // F_K

        public int ProductId { set; get; }
        public int UserId { set; get; }

        public virtual User User { set; get; }
        public virtual Product Product { set; get; }
    }
}