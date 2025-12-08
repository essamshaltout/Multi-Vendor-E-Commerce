using Multi_Vendor_E_Commerce.Enums;

namespace Multi_Vendor_E_Commerce.Data.Entites
{
    public class User
    {
        public User() { }
        public int UserId { get; set; }
        public string Name { set; get; }
        public string Email { set; get; }
        public string PasswordHash { set; get; }
        public string Phone { set; get; }
        public DateTime CreatedAt { set; get; }
        public DateTime UpdatedAt { set; get; }
        public bool IsActive { set; get; }
        public UserRole Role { set; get; }

        public virtual Vendor? Vendor { set; get; }
        public virtual ICollection<Order> Orders { set; get; } = new List<Order>();
        public virtual ICollection<CartItem> CartItems { set; get; } = new List<CartItem>();
        public virtual ICollection<ProductReview> ProductReviews { set; get; } = new List<ProductReview>();
        public virtual ICollection<AdminLog> AdminLogs { get; set; } = new List<AdminLog>();
        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();


    }
}

/*
    user_role ENUM('User','Customer','Vendor'),
*/