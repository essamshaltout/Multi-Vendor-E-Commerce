namespace Multi_Vendor_E_Commerce.Data.Entites
{
    public class ProductReview
    {
        public ProductReview() { }

        public int ProductReviewId { set; get; }
        public int Rating { set; get; }
        public string Comment { set; get; }
        public DateTime CreatedAt { set; get; }


        // F_K

        public int ProductId { set; get; }
        public int UserId { set; get; }

        public virtual Product Product { set; get; }
        public virtual User User { set; get; }



    }
}