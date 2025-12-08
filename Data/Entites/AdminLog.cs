namespace Multi_Vendor_E_Commerce.Data.Entites
{
    public class AdminLog
    {
        public AdminLog() { }
        public int LogId { set; get; }
        public string ActionType { set; get; }
        public string Description { set; get; }
        public DateTime CreatedAt { set; get; }

        // F_K
        public int AdminId { set; get; }
        public virtual User Admin { get; set; }



    }
}