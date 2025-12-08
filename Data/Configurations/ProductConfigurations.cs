using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multi_Vendor_E_Commerce.Data.Entites;
using Multi_Vendor_E_Commerce.Enums;

namespace Multi_Vendor_E_Commerce.Data.Configurations
{
    public class ProductConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(a => a.ProductId);
            builder.Property(a => a.ProductId).HasColumnName("product_id").ValueGeneratedOnAdd();
            builder.Property(a => a.CreatedAt).HasColumnName("created_at");
            builder.Property(a => a.UpdatedAt).HasColumnName("updated_at");
            builder.Property(a => a.VendorId).HasColumnName("vendor_id");
            builder.Property(a => a.CategoryId).HasColumnName("category_id");

            builder.HasOne(b => b.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(b => b.Vendor)
            .WithMany(c => c.Products)
            .HasForeignKey(b => b.VendorId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}