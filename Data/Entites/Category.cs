namespace Multi_Vendor_E_Commerce.Data.Entites
{
    public class Category
    {
        public Category() { }
        public int CategoryId { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public DateTime CreatedAt { set; get; }
        public virtual ICollection<Product> Products { set; get; } = new List<Product>();

    }
}