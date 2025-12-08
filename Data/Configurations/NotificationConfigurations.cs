using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multi_Vendor_E_Commerce.Data.Entites;

namespace Multi_Vendor_E_Commerce.Data.Configurations
{
    public class NotificationConfigurations : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable("Notifications");
            builder.HasKey(a => a.NotificationId);
            builder.Property(a => a.NotificationId).HasColumnName("notification_id").ValueGeneratedOnAdd();
            builder.Property(a => a.CreatedAt).HasColumnName("created_at");
            builder.Property(a => a.IsRead).HasColumnName("is_read");
            builder.Property(a => a.UserId).HasColumnName("user_id");
            builder.HasOne(n => n.User)
           .WithMany(u => u.Notifications)
           .HasForeignKey(n => n.UserId)
           .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
