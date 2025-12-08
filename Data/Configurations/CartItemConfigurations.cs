using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multi_Vendor_E_Commerce.Data.Entites;

namespace Multi_Vendor_E_Commerce.Data.Configurations
{
    public class CartItemConfigurations : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.ToTable("CartItems");
            builder.HasKey(a => a.CartItemId);
            builder.Property(a => a.CartItemId).HasColumnName("cart_item_id").ValueGeneratedOnAdd();
            builder.Property(a => a.CreatedAt).HasColumnName("created_at");
            builder.Property(a => a.UpdatedAt).HasColumnName("updated_at");
            builder.Property(a => a.ProductId).HasColumnName("product_id");
            builder.Property(a => a.UserId).HasColumnName("user_id");
            builder.HasIndex(a => new { a.UserId, a.ProductId }).IsUnique();

            builder.HasOne(b => b.User)
            .WithMany(c => c.CartItems)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ci => ci.Product)
           .WithMany(p => p.CartItems)
           .HasForeignKey(ci => ci.ProductId)
           .OnDelete(DeleteBehavior.Cascade);



        }
    }
}