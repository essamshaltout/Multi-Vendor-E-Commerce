using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multi_Vendor_E_Commerce.Data.Entites;
using Multi_Vendor_E_Commerce.Enums;

namespace Multi_Vendor_E_Commerce.Data.Configurations
{
    public class VendorConfigurations : IEntityTypeConfiguration<Vendor>
    {
        public void Configure(EntityTypeBuilder<Vendor> builder)
        {
            builder.ToTable("Vendors");
            builder.HasKey(a => a.VendorId);
            builder.Property(a => a.VendorId).HasColumnName("vendor_id").UseMySqlIdentityColumn();
            builder.Property(a => a.CreatedAt).HasColumnName("created_at");
            builder.Property(a => a.UpdatedAt).HasColumnName("updated_at");
            builder.Property(a => a.UserId).HasColumnName("user_id");

        }
    }
}