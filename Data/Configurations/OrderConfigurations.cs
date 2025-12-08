using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multi_Vendor_E_Commerce.Data.Entites;

namespace Multi_Vendor_E_Commerce.Data.Configurations
{
    public class OrderConfigurations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");
            builder.HasKey(a => a.OrderId);
            builder.Property(a => a.OrderId).HasColumnName("order_id").ValueGeneratedOnAdd();
            builder.Property(a => a.CreatedAt).HasColumnName("created_at");
            builder.Property(a => a.UpdatedAt).HasColumnName("updated_at");
            builder.Property(a => a.TotalAmount).HasColumnName("total_amount");
            builder.Property(a => a.UserId).HasColumnName("user_id");
            builder.Property(a => a.PaymentStatus).HasColumnName("payment_status");
            builder.Property(a => a.OrderStatus).HasColumnName("order_status");

            builder.HasOne(b => b.User)
            .WithMany(c => c.Orders)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}