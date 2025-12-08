using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multi_Vendor_E_Commerce.Data.Entites;

namespace Multi_Vendor_E_Commerce.Data.Configurations
{
    public class OrderItemConfigurations : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems");
            builder.HasKey(a => a.OrderItemId);
            builder.Property(a => a.OrderItemId).HasColumnName("order_item_id").ValueGeneratedOnAdd();
            builder.Property(a => a.UnitPrice).HasColumnName("unit_price");
            builder.Property(a => a.SubTotal).HasColumnName("sub_total").HasComputedColumnSql("quantity * unit_price", stored: true); ;
            builder.Property(a => a.ProductId).HasColumnName("product_id");
            builder.Property(a => a.VendorId).HasColumnName("vendor_id");
            builder.Property(a => a.OrderId).HasColumnName("order_id");

            builder.HasOne(b => b.Vendor)
            .WithMany(c => c.OrderItems)
            .HasForeignKey(b => b.VendorId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(b => b.Product)
            .WithMany(c => c.OrderItems)
            .HasForeignKey(b => b.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(b => b.Order)
            .WithMany(c => c.OrderItems)
            .HasForeignKey(b => b.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}