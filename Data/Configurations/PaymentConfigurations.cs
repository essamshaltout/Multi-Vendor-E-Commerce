using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multi_Vendor_E_Commerce.Data.Entites;
using Multi_Vendor_E_Commerce.Enums;

namespace Multi_Vendor_E_Commerce.Data.Configurations
{
    public class PaymentConfigurations : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");
            builder.HasKey(a => a.PaymentId);
            builder.Property(a => a.PaymentId).HasColumnName("payment_id").ValueGeneratedOnAdd();
            builder.Property(a => a.TransactionRef).HasColumnName("transaction_ref");
            builder.Property(a => a.PaidAt).HasColumnName("paid_at");
            builder.Property(a => a.PaymentStatus).HasColumnName("payment_status");
            builder.Property(a => a.OrderId).HasColumnName("order_id");
            builder.HasOne(p => p.Order)
           .WithOne(o => o.Payment)
           .HasForeignKey<Payment>(p => p.OrderId)
           .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
