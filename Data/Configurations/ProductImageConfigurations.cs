using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multi_Vendor_E_Commerce.Data.Entites;

namespace Multi_Vendor_E_Commerce.Data.Configurations
{
    public class ProductImageConfigurations : IEntityTypeConfiguration<ProductImage>
    {
        public void Configure(EntityTypeBuilder<ProductImage> builder)
        {
            builder.ToTable("ProductImages");
            builder.HasKey(a => a.ProductImageId);
            builder.Property(a => a.ProductImageId).HasColumnName("product_image_id").ValueGeneratedOnAdd();
            builder.Property(a => a.CreatedAt).HasColumnName("created_at");
            builder.Property(a => a.ProductId).HasColumnName("product_id");

            builder.HasOne(b => b.Product)
            .WithMany(c => c.ProductImages)
            .HasForeignKey(b => b.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}