using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multi_Vendor_E_Commerce.Data.Entites;

namespace Multi_Vendor_E_Commerce.Data.Configurations
{
    public class ProductReviewConfigurations : IEntityTypeConfiguration<ProductReview>
    {
        public void Configure(EntityTypeBuilder<ProductReview> builder)
        {
            builder.ToTable("ProductReviews");
            builder.HasKey(a => a.ProductReviewId);
            builder.Property(a => a.ProductReviewId).HasColumnName("product_review_id").ValueGeneratedOnAdd();
            builder.Property(a => a.CreatedAt).HasColumnName("created_at");
            builder.Property(a => a.ProductId).HasColumnName("product_id");
            builder.Property(a => a.UserId).HasColumnName("user_id");

            builder.HasOne(b => b.User)
            .WithMany(c => c.ProductReviews)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(b => b.Product)
            .WithMany(c => c.ProductReviews)
            .HasForeignKey(b => b.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}