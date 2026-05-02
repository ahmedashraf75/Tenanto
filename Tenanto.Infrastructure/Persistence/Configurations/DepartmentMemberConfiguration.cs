using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tenanto.Domain.Entities.Identity;

namespace Tenanto.Infrastructure.Persistence.Configurations
{
    public class DepartmentMemberConfiguration : IEntityTypeConfiguration<DepartmentMember>
    {
        public void Configure(EntityTypeBuilder<DepartmentMember> builder)
        {
            builder.HasKey(dm => dm.Id);

            // Ensure a user can only join a department once
            builder.HasIndex(dm => new { dm.UserId, dm.DepartmentId })
                .IsUnique();
        }
    }
}
