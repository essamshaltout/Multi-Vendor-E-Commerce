namespace Multi_Vendor_E_Commerce.Data.Entites
{
    public class Notification
    {
        public Notification() { }
        public int NotificationId { get; set; }
        public string Title { set; get; }
        public string Message { set; get; }
        public DateTime CreatedAt {  get; set; }
        public bool IsRead {  get; set; }

        // F_K

        public int UserId { set; get; }
        public User User { set; get; }
    }
}