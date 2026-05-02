using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tenanto.Domain.Entities.Tenancy;

namespace Tenanto.Infrastructure.Persistence.Configurations
{
    public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
    {
        public void Configure(EntityTypeBuilder<Tenant> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(t => t.TenantKey)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(t => t.TenantKey)
                .IsUnique();

            // A Tenant can have many Departments, no navigation property from Department to Tenant is required but ForeignKey is defined.
            builder.HasMany(t => t.Departments)
                .WithOne()
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
