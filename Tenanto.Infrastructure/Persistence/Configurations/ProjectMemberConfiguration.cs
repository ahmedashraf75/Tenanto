using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tenanto.Domain.Entities.Identity;

namespace Tenanto.Infrastructure.Persistence.Configurations
{
    public class ProjectMemberConfiguration : IEntityTypeConfiguration<ProjectMember>
    {
        public void Configure(EntityTypeBuilder<ProjectMember> builder)
        {
            builder.HasKey(pm => pm.Id);

            // Ensure a user can only join a project once
            builder.HasIndex(pm => new { pm.UserId, pm.ProjectId })
                .IsUnique();
        }
    }
}
