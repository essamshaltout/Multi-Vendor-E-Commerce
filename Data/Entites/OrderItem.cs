namespace Multi_Vendor_E_Commerce.Data.Entites
{
    public class OrderItem
    {
        public OrderItem() { }
        public int OrderItemId { get; set; }
        public int Quantity { get; set; }
        public int UnitPrice { get; set; }
        public int SubTotal { get; set; }

        // F_K
        public int ProductId { get; set; }
        public int VendorId { get; set; }
        public int OrderId { get; set; }

        public virtual Vendor Vendor { set; get; }
        public virtual Product Product { set; get; }
        public virtual Order Order { set; get; }



    }
}