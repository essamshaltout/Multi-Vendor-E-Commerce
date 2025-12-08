using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multi_Vendor_E_Commerce.Data.Entites;

namespace Multi_Vendor_E_Commerce.Data.Configurations
{
    public class AdminLogConfigurations : IEntityTypeConfiguration<AdminLog>
    {
        public void Configure(EntityTypeBuilder<AdminLog> builder)
        {
            builder.ToTable("AdminLogs");
            builder.HasKey(a => a.LogId);
            builder.Property(a => a.LogId).HasColumnName("log_id").ValueGeneratedOnAdd();
            builder.Property(a => a.ActionType).HasColumnName("action_type");
            builder.Property(a => a.CreatedAt).HasColumnName("created_at");
            builder.Property(a => a.AdminId).HasColumnName("admin_id");
            builder.HasOne(a => a.Admin)
           .WithMany(u => u.AdminLogs)
           .HasForeignKey(a => a.AdminId)
           .OnDelete(DeleteBehavior.Cascade);

        }
    }
}